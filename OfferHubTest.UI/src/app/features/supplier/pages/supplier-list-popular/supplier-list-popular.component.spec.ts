import { ComponentFixture, TestBed } from '@angular/core/testing';

import { SupplierListPopularComponent } from './supplier-list-popular.component';

describe('SupplierListPopularComponent', () => {
  let component: SupplierListPopularComponent;
  let fixture: ComponentFixture<SupplierListPopularComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SupplierListPopularComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(SupplierListPopularComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
