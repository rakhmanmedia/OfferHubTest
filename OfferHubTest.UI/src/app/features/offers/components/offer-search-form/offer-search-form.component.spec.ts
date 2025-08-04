import { ComponentFixture, TestBed } from '@angular/core/testing';

import { OfferSearchFormComponent } from './offer-search-form.component';

describe('OfferSearchFormComponent', () => {
  let component: OfferSearchFormComponent;
  let fixture: ComponentFixture<OfferSearchFormComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [OfferSearchFormComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(OfferSearchFormComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
