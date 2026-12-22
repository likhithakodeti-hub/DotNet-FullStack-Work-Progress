
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';

import {
  FormArray,
  FormBuilder,
  FormGroup,
  ReactiveFormsModule,
  Validators,
  ValidatorFn,
  AbstractControl,
  ValidationErrors
} from '@angular/forms';

import { ApplicationService } from '../../services/application';
import { Application } from '../../models/application.model';

import { nameValidator } from '../../validators/name.validator';
import { emailDomainValidator } from '../../validators/email-domain.validator';
import { passwordStrengthValidator } from '../../validators/password-strength.validator';
import { passwordMatchValidator } from '../../validators/password-match.validator';
import { minimumAgeValidator } from '../../validators/minimum-age.validator';
import { usernameValidator } from '../../validators/username.validator';

@Component({
  selector: 'app-job-application',
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './job-application.html',
  styleUrl: './job-application.css'
})
export class JobApplication implements OnInit {

  applicationForm!: FormGroup;

  constructor(
    private fb: FormBuilder,
    private applicationService: ApplicationService,
    private router: Router
  ) {}

  ngOnInit(): void {

    this.applicationForm = this.fb.group({

      // Personal Information
      personalInformation: this.fb.group({
        fullName: ['', [
          Validators.required,
          Validators.minLength(3),
          nameValidator()
        ]],

        email: ['', [
          Validators.required,
          Validators.email,
          emailDomainValidator(['gmail.com', 'outlook.com', 'yahoo.com'])
        ]],

        phoneNumber: ['', [
          Validators.required,
          Validators.pattern(/^[0-9]{10}$/)
        ]],

        dateOfBirth: ['', [
          Validators.required,
          minimumAgeValidator(18)
        ]],

        gender: ['', Validators.required],
        address: ['', [
          Validators.required,
          Validators.minLength(10)
        ]],
        city: ['', Validators.required],

        pinCode: ['', [
          Validators.required,
          Validators.pattern(/^[0-9]{6}$/)
        ]]
      }),

      // Educational Information
      educationalInformation: this.fb.group({
        qualification: ['', Validators.required],
        specialization: ['', Validators.required],
        collegeName: ['', Validators.required],

        graduationYear: ['', [
          Validators.required,
          Validators.max(new Date().getFullYear())
        ]],

        percentage: ['', [
          Validators.required,
          Validators.min(0),
          Validators.max(100)
        ]]
      }),

      // Professional Information
      professionalInformation: this.fb.group({
        jobRole: ['', Validators.required],
        experienceType: ['', Validators.required],
        yearsOfExperience: [''],
        previousCompany: [''],

        expectedSalary: ['', [
          Validators.required,
          Validators.min(15000)
        ]],

        preferredLocation: ['', Validators.required],
        noticePeriod: ['']
      }),

      // Account Information
      accountInformation: this.fb.group({

        username: ['', [
          Validators.required,
          Validators.minLength(5),
          usernameValidator()
        ]],

        password: ['', [
          Validators.required,
          Validators.minLength(6),
          passwordStrengthValidator()
        ]],

        confirmPassword: ['', Validators.required],

        termsAccepted: [false, Validators.requiredTrue]

      }, {
        validators: passwordMatchValidator()
      }),

      // Skills FormArray
      skills: this.fb.array(
        [this.createSkill()],
        { validators: this.noDuplicateSkillsValidator }
      ),

      // Projects FormArray
      projects: this.fb.array([])

    });

    this.setupExperienceValidation();
  }

  // Create one skill
  createSkill(): FormGroup {
    return this.fb.group({
      skillName: ['', Validators.required],
      proficiencyLevel: ['', Validators.required]
    });
  }

  // Create one project
  createProject(): FormGroup {
    return this.fb.group({
      projectTitle: ['', Validators.required],
      technologiesUsed: ['', Validators.required],

      projectDescription: ['', [
        Validators.required,
        Validators.minLength(20)
      ]],

      githubUrl: ['', Validators.pattern(/^https?:\/\/.+/)]
    });
  }

  // Skills FormArray getter
  get skills(): FormArray {
    return this.applicationForm.get('skills') as FormArray;
  }

  // Projects FormArray getter
  get projects(): FormArray {
    return this.applicationForm.get('projects') as FormArray;
  }

  // Add skill
  addSkill(): void {
    if (this.skills.length < 10) {
      this.skills.push(this.createSkill());
    }
  }

  // Remove skill
  removeSkill(index: number): void {
    if (this.skills.length > 1) {
      this.skills.removeAt(index);
    }
  }

  // Add project
  addProject(): void {
    this.projects.push(this.createProject());
  }

  // Remove project
  removeProject(index: number): void {
    this.projects.removeAt(index);
  }

  // Prevent duplicate skills
  noDuplicateSkillsValidator: ValidatorFn = (
    control: AbstractControl
  ): ValidationErrors | null => {

    const skills = control.value as {
      skillName: string;
      proficiencyLevel: string;
    }[];

    if (!skills || skills.length === 0) {
      return { requiredSkills: true };
    }

    const names = skills
      .map(skill => skill.skillName?.trim().toLowerCase())
      .filter(name => name);

    const hasDuplicates = names.length !== new Set(names).size;

    return hasDuplicates ? { duplicateSkills: true } : null;
  };

  // Conditional experience validation
  setupExperienceValidation(): void {

    const professionalGroup =
      this.applicationForm.get('professionalInformation') as FormGroup;

    const experienceType = professionalGroup.get('experienceType');

    const years = professionalGroup.get('yearsOfExperience');
    const company = professionalGroup.get('previousCompany');
    const notice = professionalGroup.get('noticePeriod');

    experienceType?.valueChanges.subscribe(value => {

      if (value === 'Experienced') {

        years?.setValidators([
          Validators.required,
          Validators.min(0.1)
        ]);

        company?.setValidators(Validators.required);
        notice?.setValidators(Validators.required);

      } else {

        years?.clearValidators();
        company?.clearValidators();
        notice?.clearValidators();

        years?.setValue('');
        company?.setValue('');
        notice?.setValue('');
      }

      years?.updateValueAndValidity();
      company?.updateValueAndValidity();
      notice?.updateValueAndValidity();

    });
  }

  // Submit Application
  onSubmit(): void {

    if (this.applicationForm.invalid) {
      this.applicationForm.markAllAsTouched();
      return;
    }

    const formValue = this.applicationForm.getRawValue();

    const applicationData = {
      personalInformation: formValue.personalInformation,

      educationalInformation: {
        ...formValue.educationalInformation,
        graduationYear: Number(
          formValue.educationalInformation.graduationYear
        ),
        percentage: Number(
          formValue.educationalInformation.percentage
        )
      },

      professionalInformation: {
        ...formValue.professionalInformation,

        yearsOfExperience:
          formValue.professionalInformation.yearsOfExperience
            ? Number(formValue.professionalInformation.yearsOfExperience)
            : null,

        expectedSalary: Number(
          formValue.professionalInformation.expectedSalary
        )
      },

      skills: formValue.skills,
      projects: formValue.projects
    };

    this.applicationService.addApplication(
      applicationData as Omit<Application, 'id'>
    );

    alert('Application submitted successfully!');

    this.router.navigate(['/applications']);
  }
  // Reset Application Form
resetForm(): void {

  this.applicationForm.reset();

  // Reset Skills FormArray
  this.skills.clear();
  this.skills.push(this.createSkill());

  // Reset Projects FormArray
  this.projects.clear();
}

// Demonstrate setValue()
fillSamplePersonalInformation(): void {
  this.applicationForm.get('personalInformation')?.setValue({
    fullName: 'Rahul Kumar',
    email: 'rahul@gmail.com',
    phoneNumber: '9876543210',
    dateOfBirth: '2002-05-15',
    gender: 'Male',
    address: '123 Main Road, Near Bus Stand',
    city: 'Vijayawada',
    pinCode: '520001'
  });
}

// Demonstrate patchValue()
updatePersonalInformation(): void {
  this.applicationForm.get('personalInformation')?.patchValue({
    fullName: 'Rahul Updated',
    city: 'Hyderabad'
  });
}


}
