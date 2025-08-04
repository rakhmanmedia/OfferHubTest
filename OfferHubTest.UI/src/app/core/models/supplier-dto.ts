export interface SupplierDTO {
    name: string;
    creationDate: Date;
}

export interface SupplierReadDTO extends SupplierDTO {
    id: number;
    offersCount: number;
}