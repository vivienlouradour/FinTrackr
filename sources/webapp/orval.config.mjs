// Generates the API client from the OpenAPI document written by the backend build.
export default {
  fintrackr: {
    input: '../backend/openapi/openapi.json',
    output: {
      // One file per API, named after its tag in the backend, plus api.schemas.ts for the types
      mode: 'tags',
      target: 'src/app/api/generate/api.ts',
      clean: true,
      client: 'angular',
      override: {
        angular: {
          // Reads use httpResource, writes use a service based on HttpClient
          retrievalClient: 'httpResource',
        },
      },
    },
  },
};
