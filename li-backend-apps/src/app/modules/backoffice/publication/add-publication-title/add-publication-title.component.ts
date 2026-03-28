import { HttpParams } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, OnInit } from '@angular/core';
import { FormArray, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router, ActivatedRoute } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { AppConstants } from 'src/app/constants/app.constants';
import { AppMessages } from 'src/app/constants/app.messages';
import { AccessCodeService } from 'src/app/services/backoffice/accesscode/accesscode.service';
import { PublicationTitleService } from 'src/app/services/backoffice/publicationtitle/publicationtitle.service';
import { AccessCode } from 'src/app/shared/models/accesscode/accesscode.model';
import { PublicationTitle } from 'src/app/shared/models/publications/publicationTitle.model';
import { PublicationTitles } from 'src/app/shared/models/publications/publicationTitles.model';

@Component({
  selector: 'app-add-publication-title',
  templateUrl: './add-publication-title.component.html',
  styleUrls: ['./add-publication-title.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class AddPublicationTitleComponent implements OnInit {
  readonly appConstants: typeof AppConstants = AppConstants;
  readonly appMessages: typeof AppMessages = AppMessages;
  publicationTitleForm: FormGroup;
  submitted = false;
  editMode = false;
  publicationTitleToEdit!: PublicationTitles;
  accessCodes: AccessCode[] = [];
  filterAccessCode: string = '';
  types = [this.appConstants.PUBLICATION_TYPE_ANY,'BLOG','BOOK','COLLECTION','COMMENT','DIGIBIEB','GOVMNT','INTERNAL','JOURNAL','MODEL','NEWSLETTER','OTHER','REF_GUIDE','TOOL','TOPIC','WEBSITE'];
  constructor(
    private publicationTitleService: PublicationTitleService,
    private formBuilder: FormBuilder,
    private router: Router,
    private route: ActivatedRoute,
    private toastrService: ToastrService,
    private accessCodeService: AccessCodeService,
  ) {
    this.publicationTitleForm = this.formBuilder.group({
      type: ['', Validators.required],
      publicationTitle: ['', Validators.required],
      displayCode: ['', Validators.required],
      accessCodes: [''],
      isExcludeFromAllInSubscription: [false],
      isDisplayOnAccessRightsPage: [false],
      activeOptions: ['N'],
      isbn: [''],
      externalCodes: this.formBuilder.array([]),
      metaFilterTypeOptions: ['N'],
      thesaurus: this.formBuilder.array([]),
      monitorLimit: [-1],
      isTitleIsReferenceGuide: [false],
      typeInReference: [false],
      overAllTitle: [''],
      sortingPriority: [''],
      feedUrl: [''],
      contentsUrl: [''],
      inSourcePage: [false],
      publicationStart: [''],
      embargoDate: [''],
      publicationEnd: [''],
      publicationAvailabilityInBasicService: [''],
      publicationOrderInformation: [''],
      publicationSpecicalFeatures: [''],
      publicationDescription: [''],
      publicationAvailability: [''],
      contentManagerNotes: [''],
          });
  }

  onAccessCodeSelect(selectedAccessCode: AccessCode) {
    this.filterAccessCode = selectedAccessCode.accessCode;
  }

  ngOnInit(): void {
    this.route.params.subscribe((params) => {
      const publicationTitle = params['id'];
      if (publicationTitle) {
        this.loadPublicationTitleToEdit(publicationTitle);
      }
    })
    this.loadAccessCodes();
  }

  savePublicationTitle() {
    this.submitted = true;
    if (this.publicationTitleForm.invalid) {
      return;
    }
    const publicationTitleData = this.publicationTitleForm.value as PublicationTitle;
    if (this.editMode && this.publicationTitleToEdit) {
      publicationTitleData.id = this.publicationTitleToEdit.title.id;
      publicationTitleData.dateCreated = this.publicationTitleToEdit.title.dateCreated;
      publicationTitleData.dateModified = new Date().toISOString();
      publicationTitleData.type = this.publicationTitleToEdit.title.type;
      this.publicationTitleService.updatePublicationTitle(publicationTitleData).subscribe({
        next: () => {
          this.toastrService.success(AppMessages.PUBLICATION_TITLE_UPDATE_SUCCESS_MESSAGE);
          this.router.navigate(['/backoffice/publicationtitles']);
        }
      })
    } else {
      this.publicationTitleService.createPublicationTitle(publicationTitleData).subscribe({
        next: () => {
          this.toastrService.success(AppMessages.PUBLICATION_TITLE_CREATE_SUCCESS_MESSAGE);
          this.router.navigate(['/backoffice/publicationtitles']);
        }
      })
    }
  }

  loadAccessCodes() {
    let params = new HttpParams()
    if (this.filterAccessCode !== '') {
      params = params.set('q', this.filterAccessCode);
    }
    this.accessCodeService.getAllAccessCodes(params)
      .subscribe({
        next: (accessCodeList) => {
          this.accessCodes = accessCodeList.accessCodes;
        }
      });
  }

  externalCodes(): FormArray {
    return this.publicationTitleForm.get('externalCodes') as FormArray;
  }

  thesaurus(): FormArray {
    return this.publicationTitleForm.get('thesaurus') as FormArray;
  }

  addExternalCode() {
    this.externalCodes().push(this.formBuilder.group({
      externalCode: '',
      isPrimary: false
    }));
  }

  addThesaurus() {
    this.thesaurus().push(this.formBuilder.group({
      thesaurus: '',
    }));
  }

  removeThesaurus(index: number) {
    this.thesaurus().removeAt(index);
  }

  removeExternalCode(index: number) {
    this.externalCodes().removeAt(index);
  }

  private loadPublicationTitleToEdit(id: number): void {
    this.publicationTitleService.getPublicationById(id).subscribe({
      next: (publicationTitle) => {
        if (publicationTitle) {
          this.editMode = true;
          this.publicationTitleToEdit = publicationTitle;
          this.publicationTitleForm.patchValue(publicationTitle.title);
        }
      }
    });
  }

  onTypeSelected(event: any){
    this.publicationTitleForm.value.type = event;
  }

}
