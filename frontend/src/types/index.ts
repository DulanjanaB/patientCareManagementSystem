// User and Authentication Types
export interface User {
  id: string;
  username: string;
  email: string;
  firstName: string;
  lastName: string;
  roles: string[];
}

export interface LoginRequest {
  username: string;
  password: string;
}

export interface LoginResponse {
  token: string;
  user: User;
}

// Patient Types
export interface Patient {
  id: string;
  patientNumber: string;
  nationalId: string;
  phoneNumber: string;
  firstName: string;
  lastName: string;
  dateOfBirth: string;
  gender: string;
  email?: string;
  address?: string;
  bloodType?: string;
  allergies?: string;
  chronicConditions?: string;
  isActive: boolean;
  createdAt: string;
  updatedAt: string;
}

export interface CreatePatientRequest {
  nationalId: string;
  phoneNumber: string;
  firstName: string;
  lastName: string;
  dateOfBirth: string;
  gender: string;
  email?: string;
  address?: string;
  bloodType?: string;
  allergies?: string;
  chronicConditions?: string;
}

export interface UpdatePatientRequest {
  phoneNumber: string;
  email?: string;
  address?: string;
  bloodType?: string;
  allergies?: string;
  chronicConditions?: string;
  isActive?: boolean;
}

// Appointment Types
export interface Appointment {
  id: string;
  patientId: string;
  patientName: string;
  doctorId: string;
  doctorName: string;
  appointmentDate: string;
  startTime: string;
  endTime: string;
  status: string;
  reasonForVisit: string;
  notes: string;
  createdAt: string;
}

export interface CreateAppointmentRequest {
  patientId: string;
  doctorId: string;
  appointmentDate: string;
  startTime: string;
  endTime: string;
  reasonForVisit: string;
  notes?: string;
}

export interface UpdateAppointmentRequest {
  appointmentDate: string;
  startTime: string;
  endTime: string;
  status: string;
  reasonForVisit: string;
  notes?: string;
}

export interface TimeSlot {
  startTime: string;
  endTime: string;
  isAvailable: boolean;
}

export interface DoctorSchedule {
  doctorId: string;
  doctorName: string;
  appointments: Appointment[];
  availableSlots: TimeSlot[];
}

export interface Doctor {
  id: string;
  username: string;
  firstName: string;
  lastName: string;
  email: string;
}
