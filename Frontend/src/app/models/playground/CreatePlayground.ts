export interface CreatePlayground {
  id: string;
  name: string;
  location: string;
  pricePerHour: number;
  ownerId: string;
  description: string;
  imageFile: File;
  sport?: string;
}
