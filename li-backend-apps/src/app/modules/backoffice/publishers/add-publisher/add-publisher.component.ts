import { ChangeDetectionStrategy, Component } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { AppConstants } from 'src/app/constants/app.constants';
import { AppMessages } from 'src/app/constants/app.messages';
import { PublisherService } from 'src/app/services/backoffice/publisher/publisher.service';
import { Publisher } from 'src/app/shared/models/publisher/publisher.model';

@Component({
  selector: 'app-add-publisher',
  templateUrl: './add-publisher.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class AddPublisherComponent {
  publisherForm: FormGroup;
  submitted = false;
  editMode = false;
  publisherToEdit: Publisher | null = null;
  isOpen = false;
  readonly appMessages: typeof AppMessages = AppMessages;
  readonly appConstants: typeof AppConstants = AppConstants;

  constructor(
    private publisherService: PublisherService,
    private formBuilder: FormBuilder,
    private router: Router,
    private route: ActivatedRoute,
    private toastrService: ToastrService
  ) {
    this.publisherForm = this.formBuilder.group({
      name: ['', Validators.required],
      notes: ['', Validators.maxLength(200)],
      status: [''],
      dateCreated: [new Date().toISOString()],
      lastModified: [new Date().toISOString()],
    });
  }

  ngOnInit(): void {
    this.route.params.subscribe((params) => {
      const publiherId = params['id'];
      if (publiherId) {
        this.loadPublisherToEdit(parseInt(publiherId));
      }
    });
  }

  savePublisher() {
    this.submitted = true;
    if (this.publisherForm.invalid) {
      return;
    }
    const publisher = this.publisherForm.value as Publisher;
    if (this.editMode && this.publisherToEdit) {
      publisher.id = this.publisherToEdit.id;
      publisher.dateCreated = this.publisherToEdit.dateCreated;
      publisher.lastModified = new Date().toISOString();
      publisher.status =
        this.publisherForm.value.status === this.appConstants.ACTIVE
          ? 'Y'
          : 'N';
      this.publisherService.updatePublisher(publisher).subscribe({
        next: () => {
          this.toastrService.success(
            AppMessages.ACCESSCODE_UPDATE_SUCCESS_MESSAGE
          );
          this.router.navigate(['/backoffice/publishers']);
        },
      });
    } else {
      this.publisherService.createPublisher(publisher).subscribe({
        next: () => {
          this.toastrService.success(
            AppMessages.ACCESSCODE_CREATE_SUCCESS_MESSAGE
          );
          this.router.navigate(['/backoffice/publishers']);
        },
      });
    }
  }

  deletePublisher() {
    if (this.editMode && this.publisherToEdit) {
      this.publisherService.deletePublisher(this.publisherToEdit.id).subscribe({
        next: () => {
          this.toastrService.success(
            AppMessages.PUBLISHER_DELETE_SUCCESS_MESSAGE
          );
          this.router.navigate(['/backoffice/publishers']);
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

  private loadPublisherToEdit(id: number): void {
    this.publisherService.getPublisherId(id).subscribe({
      next: (publisher) => {
        this.editMode = true;
        this.publisherToEdit = publisher;
        this.publisherToEdit.status =
          publisher.status == 'Y' ? 'Active' : 'InActive';
        this.publisherForm.patchValue(publisher);
      },
    });
  }
}
