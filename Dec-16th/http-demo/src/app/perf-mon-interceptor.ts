
import {
  HttpInterceptorFn,
  HttpEventType
} from '@angular/common/http';

import { tap } from 'rxjs';

export const perfMonInterceptor: HttpInterceptorFn = (req, next) => {

  const startTime = Date.now();
  return next(req).pipe(
    tap(event => {

      if (event.type === HttpEventType.Response) {

        const endTime = Date.now();
        const executionTime = endTime - startTime;

        console.log(
          `${req.method} ${req.urlWithParams} completed in ${executionTime} ms`
        );

      }

    })

  );

};
