import { Inject, Injectable } from '@angular/core';
import { OFFERHUB_API_URL } from '../tokens/app-injection-tokens';
import { HttpClient, HttpParams } from '@angular/common/http';
import { catchError, Observable } from 'rxjs';
import { BaseResponse } from '../models/base-response';
import { OfferSearchResult } from '../models/offer-search-result';
import { OfferSearchFilter } from '../models/offer-search-filter';

@Injectable({
  providedIn: 'root'
})
export class OfferService {

  constructor(
    @Inject(OFFERHUB_API_URL) private offerHubApi: string,
    private http: HttpClient
  ) { }

  getAll(): Observable<BaseResponse<OfferSearchResult>> {
    return this.http.get<BaseResponse<OfferSearchResult>>(`${this.offerHubApi}/api/offer/get-all-offers`)
      .pipe(catchError(err => { throw err }));
  }

  searchOffer(filter: OfferSearchFilter): Observable<BaseResponse<OfferSearchResult>> {
    const params = new HttpParams({
      fromObject: {
        brand: filter.brand ?? '',
        model: filter.model ?? '',
        supplierName: filter.supplierName ?? ''
      }
    });
    return this.http.get<BaseResponse<OfferSearchResult>>(`${this.offerHubApi}/api/offer/search-offer`, { params })
      .pipe(catchError(err => { throw err }));;
  }
}
