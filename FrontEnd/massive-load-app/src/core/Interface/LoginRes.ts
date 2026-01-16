export interface LoginRes {
  access_token: string;
  user: { password: string; email: string };
}