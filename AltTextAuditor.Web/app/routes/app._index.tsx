import { useEffect, useMemo, useRef, useState } from "react";
import type { CSSProperties } from "react";
import type {
  ActionFunctionArgs,
  HeadersFunction,
  LoaderFunctionArgs,
} from "react-router";
import {
  useFetcher,
  useLoaderData,
  useRevalidator,
  useNavigate,
  useNavigation,
} from "react-router";
import { useAppBridge } from "@shopify/app-bridge-react";
import { boundary } from "@shopify/shopify-app-react-router/server";

import { backendFetch } from "../backend.server";

type AuditStatus = "all" | "not_audited" | "ok" | "issues_found";

type ProductSummary = {
  id: string;
  title: string;
  imageUrl: string | null;
  status: Exclude<AuditStatus, "all">;
  issues: string;
};

type ProductListResponse = {
  products: ProductSummary[];
  pageInfo: {
    hasNextPage: boolean;
    hasPreviousPage: boolean;
    startCursor: string | null;
    endCursor: string | null;
  };
};

type StartAuditResponse = {
  jobId: string;
  message: string;
};

type AuditJobStatusResponse = {
  jobId: string;
  status: "queued" | "processing" | "completed" | "failed";
  message?: string;
};

type ActionData =
  | { ok: true; jobId: string; message: string }
  | { ok: false; message: string };

const statusLabels: Record<ProductSummary["status"], string> = {
  not_audited: "Not audited",
  ok: "OK",
  issues_found: "Issues found",
};
const visiblePageSize = 10;
const batchSize = 50;

export const loader = async ({ request }: LoaderFunctionArgs) => {
  const url = new URL(request.url);
  const status = (url.searchParams.get("status") || "all") as AuditStatus;
  const after = url.searchParams.get("after");
  const before = url.searchParams.get("before");
  const page = Math.max(1, Number.parseInt(url.searchParams.get("page") ?? "1", 10) || 1);
  const params = new URLSearchParams();
  params.set("pageSize", batchSize.toString());

  if (status !== "all") {
    params.set("status", status);
  }

  if (after) {
    params.set("after", after);
  }

  if (before) {
    params.set("before", before);
  }

  try {
    const response = await backendFetch<ProductListResponse>(
      request,
      `/api/products?${params.toString()}`,
    );

    return {
      ...response,
      page,
      status,
      error: null,
    };
  } catch (error) {
    return {
      products: [],
      pageInfo: {
        hasNextPage: false,
        hasPreviousPage: false,
        startCursor: null,
        endCursor: null,
      },
      page,
      status,
      error:
        error instanceof Error
          ? error.message
          : "Products could not be loaded.",
    };
  }
};

export const action = async ({
  request,
}: ActionFunctionArgs): Promise<ActionData> => {
  const formData = await request.formData();
  const productIdsValue = formData.get("productIds");

  if (typeof productIdsValue !== "string") {
    return { ok: false, message: "Select at least one product to audit." };
  }

  const productIds = JSON.parse(productIdsValue) as string[];

  try {
    const response = await backendFetch<StartAuditResponse>(
      request,
      "/api/audits",
      {
        method: "POST",
        body: JSON.stringify(productIds),
      },
    );

    return {
      ok: true,
      jobId: response.jobId,
      message: response.message,
    };
  } catch (error) {
    return {
      ok: false,
      message:
        error instanceof Error ? error.message : "The audit could not start.",
    };
  }
};

export default function AltTextAudit() {
  const { products, pageInfo, page, status, error } = useLoaderData<typeof loader>();
  const fetcher = useFetcher<ActionData>();
  const revalidator = useRevalidator();
  const navigation = useNavigation();
  const navigate = useNavigate();
  const shopify = useAppBridge();
  const [selectedIds, setSelectedIds] = useState<Set<string>>(new Set());
  const [activeJobId, setActiveJobId] = useState<string | null>(null);
  const pollIntervalRef = useRef<number | null>(null);
  const handledTerminalJobIdRef = useRef<string | null>(null);
  const inFlightPollRef = useRef(false);
  const totalVisiblePages = Math.max(1, Math.ceil(products.length / visiblePageSize));
  const currentPage = Math.min(page, totalVisiblePages);
  const visibleProducts = products.slice(
    (currentPage - 1) * visiblePageSize,
    currentPage * visiblePageSize,
  );

  const isSubmitting = fetcher.state !== "idle";
  const isNavigating = navigation.state !== "idle";
  const allVisibleSelected = useMemo(
    () =>
      visibleProducts.length > 0 &&
      visibleProducts.every((product) => selectedIds.has(product.id)),
    [visibleProducts, selectedIds],
  );

  useEffect(() => {
    setSelectedIds(new Set());
  }, [products]);

  useEffect(() => {
    if (!fetcher.data) {
      return;
    }

    if (fetcher.data.ok) {
      handledTerminalJobIdRef.current = null;
      shopify.toast.show("Audit started");
      setActiveJobId(fetcher.data.jobId);
      setSelectedIds(new Set());
      return;
    }

    shopify.toast.show(fetcher.data.message, { isError: true });
  }, [fetcher.data, shopify]);

  useEffect(() => {
    if (!activeJobId) {
      if (pollIntervalRef.current !== null) {
        window.clearInterval(pollIntervalRef.current);
        pollIntervalRef.current = null;
      }
      return;
    }

    const poll = async () => {
      if (inFlightPollRef.current) {
        return;
      }

      inFlightPollRef.current = true;
      try {
        const response = await fetch(`/app/audit-jobs/${activeJobId}`, {
          headers: {
            Accept: "application/json",
          },
          credentials: "same-origin",
        });

        if (!response.ok) {
          return;
        }

        const payload = (await response.json()) as AuditJobStatusResponse;

        if (payload.jobId !== activeJobId) {
          return;
        }

        if (handledTerminalJobIdRef.current === payload.jobId) {
          return;
        }

        if (payload.status === "completed") {
          handledTerminalJobIdRef.current = payload.jobId;
          shopify.toast.show("Audit completed");
          setActiveJobId(null);
          if (pollIntervalRef.current !== null) {
            window.clearInterval(pollIntervalRef.current);
            pollIntervalRef.current = null;
          }
          revalidator.revalidate();
          return;
        }

        if (payload.status === "failed") {
          handledTerminalJobIdRef.current = payload.jobId;
          shopify.toast.show(payload.message ?? "Audit failed.", {
            isError: true,
          });
          setActiveJobId(null);
          if (pollIntervalRef.current !== null) {
            window.clearInterval(pollIntervalRef.current);
            pollIntervalRef.current = null;
          }
        }
      } catch {
        return;
      } finally {
        inFlightPollRef.current = false;
      }
    };

    void poll();
    pollIntervalRef.current = window.setInterval(() => {
      void poll();
    }, 2000);

    return () => {
      if (pollIntervalRef.current !== null) {
        window.clearInterval(pollIntervalRef.current);
        pollIntervalRef.current = null;
      }
    };
  }, [activeJobId, revalidator, shopify]);

  const updateStatusFilter = (nextStatus: AuditStatus) => {
    const params = new URLSearchParams();
    if (nextStatus !== "all") {
      params.set("status", nextStatus);
    }

    navigate({ pathname: "/app", search: params.toString() ? `?${params.toString()}` : "" });
  };

  const goToPage = (nextPage: number, cursorName?: "after" | "before", cursor?: string | null) => {
    const params = new URLSearchParams();
    if (status !== "all") {
      params.set("status", status);
    }

    params.set("page", nextPage.toString());
    if (cursorName && cursor) {
      params.set(cursorName, cursor);
    }

    navigate({ pathname: "/app", search: `?${params.toString()}` });
  };

  const goToPrevious = () => {
    if (currentPage > 1) {
      goToPage(currentPage - 1);
      return;
    }

    if (pageInfo.hasPreviousPage && pageInfo.startCursor) {
      goToPage(Math.ceil(batchSize / visiblePageSize), "before", pageInfo.startCursor);
    }
  };

  const goToNext = () => {
    if (currentPage < totalVisiblePages) {
      goToPage(currentPage + 1);
      return;
    }

    if (pageInfo.hasNextPage && pageInfo.endCursor) {
      goToPage(1, "after", pageInfo.endCursor);
    }
  };

  const toggleProduct = (productId: string, checked: boolean) => {
    setSelectedIds((current) => {
      const next = new Set(current);
      if (checked) {
        next.add(productId);
      } else {
        next.delete(productId);
      }

      return next;
    });
  };

  const toggleVisibleProducts = (checked: boolean) => {
    setSelectedIds((current) => {
      const next = new Set(current);
      for (const product of visibleProducts) {
        if (checked) {
          next.add(product.id);
        } else {
          next.delete(product.id);
        }
      }

      return next;
    });
  };

  const startAudit = () => {
    fetcher.submit(
      { productIds: JSON.stringify([...selectedIds]) },
      { method: "POST" },
    );
  };

  return (
    <s-page suppressHydrationWarning heading="Alt Text Audit">
      <s-button
        suppressHydrationWarning
        slot="primary-action"
        variant="primary"
        onClick={startAudit}
        {...(selectedIds.size === 0 || isSubmitting
          ? { disabled: true }
          : {})}
        {...(isSubmitting ? { loading: true } : {})}
      >
        Audit
      </s-button>

      {error && (
        <s-section suppressHydrationWarning>
          <s-banner suppressHydrationWarning tone="critical" heading="Products could not be loaded">
            <s-paragraph>{error}</s-paragraph>
          </s-banner>
        </s-section>
      )}

      <s-section suppressHydrationWarning>
        <div style={styles.toolbar}>
          <label style={styles.filterLabel}>
            <span style={styles.filterText}>Audit status</span>
            <select
              value={status}
              onChange={(event) =>
                updateStatusFilter(event.target.value as AuditStatus)
              }
              style={styles.select}
            >
              <option value="all">All products</option>
              <option value="not_audited">Not audited</option>
              <option value="ok">OK</option>
              <option value="issues_found">Issues found</option>
            </select>
          </label>
          <span style={styles.selectionSummary}>
            {selectedIds.size} selected
          </span>
        </div>

        <div style={styles.tableWrap} aria-busy={isNavigating}>
          <table style={styles.table}>
            <thead>
              <tr>
                <th style={styles.checkboxCell}>
                  <input
                    aria-label="Select all visible products"
                    type="checkbox"
                    checked={allVisibleSelected}
                    onChange={(event) =>
                      toggleVisibleProducts(event.target.checked)
                    }
                  />
                </th>
                <th style={styles.imageHeader}>Image</th>
                <th style={styles.header}>Title</th>
                <th style={styles.header}>Status</th>
                <th style={styles.header}>Issues</th>
              </tr>
            </thead>
            <tbody>
              {visibleProducts.map((product) => (
                <tr key={product.id}>
                  <td style={styles.checkboxCell}>
                    <input
                      aria-label={`Select ${product.title}`}
                      type="checkbox"
                      checked={selectedIds.has(product.id)}
                      onChange={(event) =>
                        toggleProduct(product.id, event.target.checked)
                      }
                    />
                  </td>
                  <td style={styles.imageCell}>
                    {product.imageUrl ? (
                      <img
                        alt=""
                        src={product.imageUrl}
                        style={styles.productImage}
                      />
                    ) : (
                      <div style={styles.imagePlaceholder}>No image</div>
                    )}
                  </td>
                  <td style={styles.titleCell}>{product.title}</td>
                  <td style={styles.bodyCell}>
                    <StatusBadge status={product.status} />
                  </td>
                  <td style={styles.bodyCell}>{product.issues}</td>
                </tr>
              ))}
              {visibleProducts.length === 0 && !error && (
                <tr>
                  <td colSpan={5} style={styles.emptyCell}>
                    No products match this audit status.
                  </td>
                </tr>
              )}
            </tbody>
          </table>
        </div>

        <div style={styles.pagination}>
          <s-button
            suppressHydrationWarning
            type="button"
            variant="secondary"
            onClick={goToPrevious}
            {...(currentPage === 1 && !pageInfo.hasPreviousPage ? { disabled: true } : {})}
          >
            Prev
          </s-button>
          <s-button
            suppressHydrationWarning
            type="button"
            variant="secondary"
            onClick={goToNext}
            {...(currentPage === totalVisiblePages && !pageInfo.hasNextPage ? { disabled: true } : {})}
          >
            Next
          </s-button>
        </div>
      </s-section>
    </s-page>
  );
}

function StatusBadge({ status }: { status: ProductSummary["status"] }) {
  const tone =
    status === "ok" ? "success" : status === "issues_found" ? "critical" : "info";

  return <s-badge suppressHydrationWarning tone={tone}>{statusLabels[status]}</s-badge>;
}

const styles = {
  toolbar: {
    alignItems: "end",
    display: "flex",
    flexWrap: "wrap",
    gap: "12px",
    justifyContent: "space-between",
    marginBlockEnd: "16px",
  },
  filterLabel: {
    display: "grid",
    gap: "6px",
    minWidth: "220px",
  },
  filterText: {
    color: "#303030",
    fontSize: "13px",
    fontWeight: 650,
  },
  select: {
    background: "#fff",
    border: "1px solid #8a8a8a",
    borderRadius: "8px",
    color: "#303030",
    font: "inherit",
    minHeight: "32px",
    padding: "4px 32px 4px 8px",
  },
  selectionSummary: {
    color: "#616161",
    fontSize: "13px",
  },
  tableWrap: {
    border: "1px solid #e3e3e3",
    borderRadius: "8px",
    overflowX: "auto" as const,
  },
  table: {
    background: "#fff",
    borderCollapse: "collapse" as const,
    inlineSize: "100%",
    minWidth: "760px",
    tableLayout: "fixed" as const,
  },
  header: {
    borderBlockEnd: "1px solid #e3e3e3",
    color: "#616161",
    fontSize: "12px",
    fontWeight: 650,
    padding: "12px",
    textAlign: "start" as const,
  },
  imageHeader: {
    borderBlockEnd: "1px solid #e3e3e3",
    color: "#616161",
    fontSize: "12px",
    fontWeight: 650,
    inlineSize: "96px",
    padding: "12px",
    textAlign: "start" as const,
  },
  checkboxCell: {
    borderBlockEnd: "1px solid #f1f1f1",
    inlineSize: "44px",
    padding: "12px",
    textAlign: "center" as const,
    verticalAlign: "middle" as const,
  },
  imageCell: {
    borderBlockEnd: "1px solid #f1f1f1",
    inlineSize: "96px",
    padding: "8px 12px",
    verticalAlign: "middle" as const,
  },
  titleCell: {
    borderBlockEnd: "1px solid #f1f1f1",
    color: "#303030",
    fontSize: "13px",
    fontWeight: 550,
    padding: "12px",
    verticalAlign: "middle" as const,
    wordBreak: "break-word" as const,
  },
  bodyCell: {
    borderBlockEnd: "1px solid #f1f1f1",
    color: "#303030",
    fontSize: "13px",
    padding: "12px",
    verticalAlign: "middle" as const,
    wordBreak: "break-word" as const,
  },
  productImage: {
    aspectRatio: "1",
    border: "1px solid #e3e3e3",
    borderRadius: "6px",
    display: "block",
    inlineSize: "56px",
    objectFit: "cover" as const,
  },
  imagePlaceholder: {
    alignItems: "center",
    aspectRatio: "1",
    background: "#f7f7f7",
    border: "1px solid #e3e3e3",
    borderRadius: "6px",
    color: "#616161",
    display: "flex",
    fontSize: "11px",
    inlineSize: "56px",
    justifyContent: "center",
    textAlign: "center" as const,
  },
  emptyCell: {
    color: "#616161",
    fontSize: "13px",
    padding: "24px",
    textAlign: "center" as const,
  },
  pagination: {
    display: "flex",
    gap: "8px",
    justifyContent: "end",
    marginBlockStart: "16px",
  },
} satisfies Record<string, CSSProperties>;

export const headers: HeadersFunction = (headersArgs) => {
  return boundary.headers(headersArgs);
};
