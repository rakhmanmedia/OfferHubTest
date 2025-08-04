import { Component, EventEmitter, Output } from '@angular/core';
import { OfferSearchFilter } from '../../../../core/models/offer-search-filter';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-offer-search-form',
  standalone: true,
  imports: [
    FormsModule
  ],
  templateUrl: './offer-search-form.component.html',
  styleUrl: './offer-search-form.component.scss'
})
export class OfferSearchFormComponent {

  filter: OfferSearchFilter = {};

  @Output() search = new EventEmitter<OfferSearchFilter>();

  onSubmit(): void {
    this.search.emit(this.filter);
  }

  onReset(): void {
    this.filter = {};
    this.search.emit(this.filter);
  }
}
