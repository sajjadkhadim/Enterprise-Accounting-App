
import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';

import { AuthService } from '../auth/auth.service';
import { WorkspaceContextService } from '../services/workspace-context.service';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const authService = inject(AuthService);
  const workspace = inject(WorkspaceContextService);

  const token = authService.getAccessToken();
  const company = workspace.selectedCompany();

  let headers = req.headers;

  if (token) {
    headers = headers.set('Authorization', `Bearer ${token}`);
  }

  if (company) {
    headers = headers.set('X-Company-Id', company.id);
  }

  return next(req.clone({ headers }));
};
