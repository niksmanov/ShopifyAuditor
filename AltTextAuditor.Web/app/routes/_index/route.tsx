import type { LoaderFunctionArgs } from "react-router";
import type { CSSProperties } from "react";
import { Form, redirect, useLoaderData } from "react-router";

import { login } from "../../shopify.server";

export const loader = async ({ request }: LoaderFunctionArgs) => {
  const url = new URL(request.url);

  if (url.searchParams.get("shop")) {
    throw redirect(`/app?${url.searchParams.toString()}`);
  }

  return { showForm: Boolean(login) };
};

export default function Login() {
  const { showForm } = useLoaderData<typeof loader>();

  return (
    <main style={styles.page}>
      <section style={styles.card}>
        <h1 style={styles.heading}>Alt Text Auditor</h1>
        <p style={styles.text}>
          Review product and description images for missing alt text inside
          Shopify admin.
        </p>
        {showForm && (
          <Form method="post" action="/auth/login" style={styles.form}>
            <label style={styles.label}>
              <span>Shop domain</span>
              <input
                name="shop"
                placeholder="your-store.myshopify.com"
                style={styles.input}
                type="text"
              />
            </label>
            <button style={styles.button} type="submit">
              Log in
            </button>
          </Form>
        )}
      </section>
    </main>
  );
}

const styles = {
  page: {
    alignItems: "center",
    background: "#f1f1f1",
    display: "flex",
    minBlockSize: "100vh",
    justifyContent: "center",
    padding: "24px",
  },
  card: {
    background: "#fff",
    border: "1px solid #e3e3e3",
    borderRadius: "8px",
    boxShadow: "0 1px 0 rgba(0, 0, 0, 0.05)",
    inlineSize: "min(100%, 420px)",
    padding: "24px",
  },
  heading: {
    color: "#303030",
    fontSize: "24px",
    lineHeight: 1.2,
    margin: "0 0 8px",
  },
  text: {
    color: "#616161",
    fontSize: "14px",
    lineHeight: 1.5,
    margin: "0 0 20px",
  },
  form: {
    display: "grid",
    gap: "12px",
  },
  label: {
    color: "#303030",
    display: "grid",
    fontSize: "13px",
    fontWeight: 650,
    gap: "6px",
  },
  input: {
    border: "1px solid #8a8a8a",
    borderRadius: "8px",
    font: "inherit",
    minBlockSize: "36px",
    padding: "6px 10px",
  },
  button: {
    background: "#303030",
    border: "0",
    borderRadius: "8px",
    color: "#fff",
    cursor: "pointer",
    font: "inherit",
    fontWeight: 650,
    minBlockSize: "36px",
    padding: "6px 12px",
  },
} satisfies Record<string, CSSProperties>;
