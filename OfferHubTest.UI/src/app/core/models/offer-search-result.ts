import { OfferReadDTO } from "./offer-dto";

export interface OfferSearchResult {
    offers: OfferReadDTO[];
    totalCount: number;
}