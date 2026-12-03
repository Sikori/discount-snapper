// Read at build time: rewrites are baked into the build, so API_URL must be set when building, too.
const api = process.env.API_URL;
if (!api && process.env.NODE_ENV === "production") throw new Error("API_URL is not set");

export default {
  output: "standalone" as const,
  // The browser only ever talks to this app; Next forwards /api/auth/* to the C# API server-side.
  rewrites: async () => [{ source: "/api/auth/:path*", destination: `${api ?? "http://localhost:5259"}/:path*` }],
};
