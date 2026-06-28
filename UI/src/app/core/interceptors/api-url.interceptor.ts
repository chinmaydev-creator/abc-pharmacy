import { HttpInterceptorFn } from "@angular/common/http";
import { environment } from "../../../environment";

export const apiUrlInterceptor: HttpInterceptorFn = (req, next) => {
    const baseUrl = environment.apiBaseUrl;

    const cloneRequest = req.clone({
        url: `${baseUrl}/${req.url}`
    })

    return next(cloneRequest);
};