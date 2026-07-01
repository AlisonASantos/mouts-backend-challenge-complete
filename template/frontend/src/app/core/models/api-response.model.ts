export interface ApiResponse<T> {
  success: boolean;
  message: string;
  data: T;
}

export interface ApiResponseList<T> {
  success: boolean;
  message: string;
  dataList: T[];
}
