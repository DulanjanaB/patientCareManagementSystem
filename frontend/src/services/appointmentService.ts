import api from './api';
import type { 
  Appointment, 
  CreateAppointmentRequest, 
  UpdateAppointmentRequest,
  DoctorSchedule,
  TimeSlot,
  Doctor
} from '../types/index';

export const appointmentService = {
  getAll: async (): Promise<Appointment[]> => {
    const response = await api.get<Appointment[]>('/appointments');
    return response.data;
  },

  getById: async (id: string): Promise<Appointment> => {
    const response = await api.get<Appointment>(`/appointments/${id}`);
    return response.data;
  },

  getByPatientId: async (patientId: string): Promise<Appointment[]> => {
    const response = await api.get<Appointment[]>(`/appointments/patient/${patientId}`);
    return response.data;
  },

  getByDoctorId: async (doctorId: string, date?: string): Promise<Appointment[]> => {
    const url = date 
      ? `/appointments/doctor/${doctorId}?date=${date}`
      : `/appointments/doctor/${doctorId}`;
    const response = await api.get<Appointment[]>(url);
    return response.data;
  },

  getTodayAppointments: async (): Promise<Appointment[]> => {
    const response = await api.get<Appointment[]>('/appointments/today');
    return response.data;
  },

  getUpcoming: async (days: number = 7): Promise<Appointment[]> => {
    const response = await api.get<Appointment[]>(`/appointments/upcoming?days=${days}`);
    return response.data;
  },

  getDoctorSchedule: async (doctorId: string, date: string): Promise<DoctorSchedule> => {
    const response = await api.get<DoctorSchedule>(`/appointments/doctor/${doctorId}/schedule?date=${date}`);
    return response.data;
  },

  create: async (appointment: CreateAppointmentRequest): Promise<Appointment> => {
    const response = await api.post<Appointment>('/appointments', appointment);
    return response.data;
  },

  update: async (id: string, appointment: UpdateAppointmentRequest): Promise<Appointment> => {
    const response = await api.put<Appointment>(`/appointments/${id}`, appointment);
    return response.data;
  },

  cancel: async (id: string): Promise<void> => {
    await api.patch(`/appointments/${id}/cancel`);
  },

  complete: async (id: string): Promise<void> => {
    await api.patch(`/appointments/${id}/complete`);
  },

  markNoShow: async (id: string): Promise<void> => {
    await api.patch(`/appointments/${id}/no-show`);
  },

  updateStatus: async (id: string, status: string): Promise<void> => {
    await api.patch(`/appointments/${id}/status`, { status });
  },

  getDoctors: async (): Promise<Doctor[]> => {
    const response = await api.get<Doctor[]>('/appointments/doctors');
    return response.data;
  },

  getAvailableTimeSlots: async (doctorId: string, date: string): Promise<TimeSlot[]> => {
    const response = await api.get<TimeSlot[]>(`/appointments/doctors/${doctorId}/available-slots?date=${date}`);
    return response.data;
  },
};
