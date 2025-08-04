import { Component, OnInit } from '@angular/core';
import { SupplierService } from '../../../../core/services/supplier.service';
import { SupplierReadDTO } from '../../../../core/models/supplier-dto';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-supplier-list-popular',
  standalone: true,
  imports: [
    CommonModule
  ],
  templateUrl: './supplier-list-popular.component.html',
  styleUrl: './supplier-list-popular.component.scss'
})
export class SupplierListPopularComponent implements OnInit {

  suppliers?: SupplierReadDTO[];
  isLoading: boolean = false;

  constructor(
    private supplierServ: SupplierService
  ) { }

  ngOnInit(): void {
    this.isLoading = true;
    this.supplierServ.getPopular()
      .subscribe({
        next: (res) => {
          setTimeout(() => {
            this.suppliers = res.result;
            this.isLoading = false;
          }, 500);
        },
        error: () => { }
      })
  }
}
