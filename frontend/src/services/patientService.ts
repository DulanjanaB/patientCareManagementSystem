import api from './api';
import type { Patient, CreatePatientRequest, UpdatePatientRequest } from '../types/index';

export const patientService = {
  getAll: async (): Promise<Patient[]> => {
    const response = await api.get<Patient[]>('/patients');
    return response.data;
  },

  getById: async (id: string): Promise<Patient> => {
    const response = await api.get<Patient>(`/patients/${id}`);
    return response.data;
  },

  create: async (patient: CreatePatientRequest): Promise<Patient> => {
    const response = await api.post<Patient>('/patients', patient);
    return response.data;
  },

  update: async (id: string, patient: UpdatePatientRequest): Promise<Patient> => {
    const response = await api.put<Patient>(`/patients/${id}`, patient);
    return response.data;
  },

  delete: async (id: string): Promise<void> => {
    await api.delete(`/patients/${id}`);
  },

  checkDuplicateNationalId: async (nationalId: string): Promise<boolean> => {
    const response = await api.get<boolean>(`/patients/check-duplicate-nationalid/${nationalId}`);
    return response.data;
  },

  checkDuplicatePhone: async (phoneNumber: string): Promise<boolean> => {
    const response = await api.get<boolean>(`/patients/check-duplicate-phone/${phoneNumber}`);
    return response.data;
  },
};
