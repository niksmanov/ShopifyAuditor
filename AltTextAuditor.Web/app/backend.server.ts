import { authenticate } from "./shopify.server";

type BackendRequestInit = Omit<RequestInit, "headers"> & {
  headers?: HeadersInit;
};

export async function backendFetch<T>(
  request: Request,
  path: string,
  init: BackendRequestInit = {},
): Promise<T> {
  const { session } = await authenticate.admin(request);
  const backendUrl =
    process.env.BACKEND_API_URL ??
    (process.env.NODE_ENV !== "production" ? "http://localhost:5286" : undefined);

  if (!backendUrl) {
    throw new Error("BACKEND_API_URL is not configured.");
  }

  const headers = new Headers(init.headers);

  headers.set("Accept", "application/json");
  headers.set("X-Shopify-Shop-Domain", session.shop);
  headers.set("X-Shopify-Access-Token", session.accessToken || "");

  const internalApiKey = process.env.BACKEND_API_KEY;
  if (internalApiKey) {
    headers.set("X-AltTextAuditor-Key", internalApiKey);
  }

  if (init.body && !headers.has("Content-Type")) {
    headers.set("Content-Type", "application/json");
  }

  const response = await fetch(`${backendUrl}${path}`, {
    ...init,
    headers,
  });

  if (!response.ok) {
    const message = await response.text();
    throw new Error(message || `Backend request failed with ${response.status}`);
  }

  return response.json() as Promise<T>;
}
