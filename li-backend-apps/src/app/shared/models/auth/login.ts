import { ILogin } from './login.interface';

export class Login implements ILogin {
  accessToken: string;
  expiresIn: Date;

  constructor(accessToken: string, expiresIn: Date) {
    this.accessToken = accessToken;
    this.expiresIn = expiresIn;
  }

  get token() {
    if (!this.expiresIn || new Date() > this.expiresIn) {
      return null;
    }
    return this.accessToken;
  }
}
