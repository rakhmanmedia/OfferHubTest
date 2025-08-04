import { Component, OnInit } from '@angular/core';
import { OfferService } from '../../../../core/services/offer.service';
import { CommonModule } from '@angular/common';
import { OfferReadDTO } from '../../../../core/models/offer-dto';
import { OfferSearchFormComponent } from "../../components/offer-search-form/offer-search-form.component";
import { OfferSearchFilter } from '../../../../core/models/offer-search-filter';

@Component({
  selector: 'app-offer-list',
  standalone: true,
  imports: [
    CommonModule,
    OfferSearchFormComponent
  ],
  templateUrl: './offer-list.component.html',
  styleUrl: './offer-list.component.scss'
})
export class OfferListComponent implements OnInit {

  offers?: OfferReadDTO[];
  totalCount: number = 0;
  isLoading: boolean = false;

  constructor(
    private offerServ: OfferService
  ) { }

  ngOnInit(): void {
    this.isLoading = true;
    this.offerServ.getAll().subscribe({
      next: (res) => {
        setTimeout(() => {
          this.offers = res.result.offers;
          this.totalCount = res.result.totalCount;
          this.isLoading = false;
        }, 500);
      }
    })
  }

  onSearch(filter: OfferSearchFilter): void {
    this.isLoading = true;
    this.offerServ.searchOffer(filter).subscribe({
      next: (res) => {
        setTimeout(() => {
          this.offers = res.result.offers;
          this.totalCount = res.result.totalCount;
          this.isLoading = false;
        }, 500);
      }
    });
  }
}
