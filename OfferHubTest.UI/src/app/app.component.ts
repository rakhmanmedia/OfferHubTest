import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { OfferListComponent } from "./features/offers/pages/offer-list/offer-list.component";
import { SupplierListPopularComponent } from "./features/supplier/pages/supplier-list-popular/supplier-list-popular.component";

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, SupplierListPopularComponent, OfferListComponent],
  templateUrl: './app.component.html',
  styleUrl: './app.component.scss'
})
export class AppComponent {
  title = 'OfferHubTest';
}
