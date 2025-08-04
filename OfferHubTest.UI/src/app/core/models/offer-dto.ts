export interface OfferDTO {
    brand: string,
    model: string,
    registrationDate: Date,
    supplierName: string
}

export interface OfferReadDTO extends OfferDTO {
    id: number
}