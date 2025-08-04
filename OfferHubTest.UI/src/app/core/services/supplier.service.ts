import { HttpClient } from '@angular/common/http';
import { Inject, Injectable } from '@angular/core';
import { OFFERHUB_API_URL } from '../tokens/app-injection-tokens';
import { BaseResponse } from '../models/base-response';
import { catchError, Observable } from 'rxjs';
import { SupplierReadDTO } from '../models/supplier-dto';

@Injectable({
  providedIn: 'root'
})
export class SupplierService {

  constructor(
      @Inject(OFFERHUB_API_URL) private offerHubApi: string,
      private http: HttpClient
    ) { }
  
    getPopular(): Observable<BaseResponse<SupplierReadDTO[]>> {
      return this.http.get<BaseResponse<SupplierReadDTO[]>>(`${this.offerHubApi}/api/supplier/get-popular-suppliers`)
      .pipe(catchError(err => { throw err }));
    } 
}
