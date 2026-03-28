export interface IAccessCodes extends IAccessCode {
  accessCodes?: IAccessCode[];
  totalItems?: number
}

export interface IAccessCode {
  id: number;
  accessCode: string;
  description: string;
  createdDate: string;
  isFree: boolean;
  lastModified: string;
}