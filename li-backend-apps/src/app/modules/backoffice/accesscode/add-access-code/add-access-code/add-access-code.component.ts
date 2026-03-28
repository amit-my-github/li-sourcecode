import { ChangeDetectionStrategy, Component } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { AppConstants } from 'src/app/constants/app.constants';
import { AppMessages } from 'src/app/constants/app.messages';
import { AccessCodeService } from 'src/app/services/backoffice/accesscode/accesscode.service';
import { AccessCode } from 'src/app/shared/models/accesscode/accesscode.model';

@Component({
  selector: 'app-add-access-code',
  templateUrl: './add-access-code.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class AddAccessCodeComponent {
  accessCodeForm: FormGroup;
  submitted = false;
  editMode = false;
  accessCodeToEdit: AccessCode | null = null;
  isOpen = false;
  readonly appMessages: typeof AppMessages = AppMessages;
  readonly appConstants: typeof AppConstants = AppConstants;

  constructor(
    private accessCodeService: AccessCodeService,
    private formBuilder: FormBuilder,
    private router: Router,
    private route: ActivatedRoute,
    private toastrService: ToastrService
  ) {
    this.accessCodeForm = this.formBuilder.group({
      accessCode: ['', Validators.required],
      description: [''],
      isFree: [false],
      createdDate: [new Date().toISOString()],
      lastModified: [new Date().toISOString()],
    });
  }

  ngOnInit(): void {
    this.route.params.subscribe((params) => {
      const accessCode = params['id'];
      if (accessCode) {
        this.loadAccessCodeToEdit(accessCode);
      }
    });
  }

  saveAccessCode() {
    this.submitted = true;
    if (this.accessCodeForm.invalid) {
      return;
    }
    const accessCodeData = this.accessCodeForm.value as AccessCode;
    if (this.editMode && this.accessCodeToEdit) {
      accessCodeData.id = this.accessCodeToEdit.id;
      accessCodeData.createdDate = this.accessCodeToEdit.createdDate;
      accessCodeData.lastModified = new Date().toISOString();
      this.accessCodeService.updateAccessCode(accessCodeData).subscribe({
        next: () => {
          this.toastrService.success(
            AppMessages.ACCESSCODE_UPDATE_SUCCESS_MESSAGE
          );
          this.router.navigate(['/backoffice/accesscodes']);
        },
      });
    } else {
      this.accessCodeService.createAccessCode(accessCodeData).subscribe({
        next: () => {
          this.toastrService.success(
            AppMessages.ACCESSCODE_CREATE_SUCCESS_MESSAGE
          );
          this.router.navigate(['/backoffice/accesscodes']);
        },
      });
    }
  }

  deleteAccessCode() {
    if (this.editMode && this.accessCodeToEdit) {
      this.accessCodeService
        .deleteAccessCode(this.accessCodeToEdit.id)
        .subscribe({
          next: () => {
            this.toastrService.success(
              AppMessages.ACCESSCODE_DELETE_SUCCESS_MESSAGE
            );
            this.router.navigate(['/backoffice/accesscodes']);
          },
        });
    }
  }

  openModal() {
    this.isOpen = true;
  }

  onCancel(origin: string) {
    if (origin === 'header' || origin === 'cancelBtn') {
      this.isOpen = false;
    }
  }

  private loadAccessCodeToEdit(id: number): void {
    this.accessCodeService.getAccessCodeById(id).subscribe({
      next: (accessCode) => {
        this.editMode = true;
        this.accessCodeToEdit = accessCode;
        this.accessCodeForm.patchValue(accessCode);
      },
    });
  }
}
