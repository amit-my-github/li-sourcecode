export class AccessCode {
  id!: number; 
  accessCode!: string;
  description!: string;
  createdDate!: string;
  isFree!: boolean;
  lastModified!: string;
}

export interface AccessCodeList {
  accessCodes: AccessCode[];
  totalItems:number 
}