import type { LoaderFunctionArgs } from "react-router";
import { data } from "react-router";

import { backendFetch } from "../backend.server";

type AuditJobStatusResponse = {
  jobId: string;
  status: "queued" | "processing" | "completed" | "failed";
  message?: string;
};

export const loader = async ({ request, params }: LoaderFunctionArgs) => {
  const jobId = params.jobId;

  if (!jobId) {
    return data({ message: "Job id is required." }, { status: 400 });
  }

  try {
    const response = await backendFetch<AuditJobStatusResponse>(
      request,
      `/api/audits/${jobId}`,
    );

    return data(response);
  } catch (error) {
    return data(
      {
        jobId,
        status: "failed" as const,
        message:
          error instanceof Error ? error.message : "Could not load audit job.",
      },
      { status: 500 },
    );
  }
};
