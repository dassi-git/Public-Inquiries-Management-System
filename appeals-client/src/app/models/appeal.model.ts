export interface Appeal {
  id: number;
  customerName: string;
  phoneNumber: string;
  issueDescription: string;
  status?: string;
  createdDate?: Date;
}
