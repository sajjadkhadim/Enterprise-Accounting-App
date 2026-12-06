
import {
    HttpErrorResponse,
    HttpInterceptorFn
  } from '@angular/common/http';
  import { catchError, throwError } from 'rxjs';
  
  export const apiErrorInterceptor: HttpInterceptorFn = (request, next) => {
    return next(request).pipe(
      catchError((error: HttpErrorResponse) => {
        let message = 'An unexpected error occurred. Please try again.';
  
        if (error.status === 0) {
          message = 'Unable to connect to the server. Check that the API is running.';
        } else if (error.status === 400) {
          message = 'The request contains invalid data.';
        } else if (error.status === 401) {
          message = 'Your session has expired. Please sign in again.';
        } else if (error.status === 403) {
          message = 'You do not have permission to perform this action.';
        } else if (error.status === 404) {
          message = 'The requested resource was not found.';
        } else if (error.status === 409) {
          message = 'A conflict occurred. Refresh the data and try again.';
        } else if (error.status >= 500) {
          message = 'A server error occurred. Please try again later.';
        }
  
        console.error('API Error:', {
          status: error.status,
          message: error.message,
          details: error.error
        });
  
        return throwError(() => ({
          ...error,
          userMessage: message
        }));
      })
    );
  };
  