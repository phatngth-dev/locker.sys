# LockSys Backoffice (Office Web)

Backoffice and installable PWA surface built with Angular 22, TypeScript 6, Angular Material 22 (Material 3), RxJS 7, and Angular Service Worker. The project skeleton was generated with the Angular CLI (`pnpm dlx @angular/cli@22.3.1 new office-web`) and is installed from the repository root pnpm workspace. SSO uses the platform identity provider through OIDC Authorization Code with PKCE. Angular is the chosen backoffice stack and requires no Vue fallback for SSO.

Status: Proposed scaffold. No business feature is implemented.

## Commands

Run from the repository root (workspace install) or use the filters below:

```bash
pnpm install
pnpm --filter @locksys/office-web dev
pnpm --filter @locksys/office-web build
pnpm --filter @locksys/office-web test
pnpm --filter @locksys/office-web e2e
just web-build
just web-test
```

## Surface rules

- Calls module CMD and QRY contracts through the platform API only.
- Holds zero direct table, broker, device, or provider access.
- Accessibility checks use Playwright and axe.
