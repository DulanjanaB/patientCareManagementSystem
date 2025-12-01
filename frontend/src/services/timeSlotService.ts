import api from './api';

export interface TimeSlot {
  id: string;
  doctorId: string;
  doctorName: string;
  date: string;
  startTime: string;
  endTime: string;
  slotDuration: number;
  maxAppointments: number;
  bookedAppointments: number;
  availableSlots: number;
  isActive: boolean;
  notes: string;
  createdAt: string;
}

export interface CreateTimeSlotRequest {
  doctorId: string;
  date: string;
  startTime: string;
  endTime: string;
  slotDuration: number;
  notes?: string;
}

export interface UpdateTimeSlotRequest {
  startTime: string;
  endTime: string;
  slotDuration: number;
  isActive: boolean;
  notes?: string;
}

export interface BulkCreateTimeSlotsRequest {
  doctorId: string;
  startDate: string;
  endDate: string;
  startTime: string;
  endTime: string;
  slotDuration: number;
  daysOfWeek: number[];
  notes?: string;
}

export interface AvailableSlot {
  time: string;
  startTime: string;
  endTime: string;
  isAvailable: boolean;
  reason: string;
}

export interface DoctorAvailability {
  doctorId: string;
  doctorName: string;
  date: string;
  timeSlots: TimeSlot[];
  availableSlots: AvailableSlot[];
}

const timeSlotService = {
  // Get time slot by ID
  async getById(id: string): Promise<TimeSlot> {
    const response = await api.get(`/timeslots/${id}`);
    return response.data;
  },

  // Create a new time slot
  async create(data: CreateTimeSlotRequest): Promise<TimeSlot> {
    const response = await api.post('/timeslots', data);
    return response.data;
  },

  // Update an existing time slot
  async update(id: string, data: UpdateTimeSlotRequest): Promise<TimeSlot> {
    const response = await api.put(`/timeslots/${id}`, data);
    return response.data;
  },

  // Delete a time slot
  async delete(id: string): Promise<void> {
    await api.delete(`/timeslots/${id}`);
  },

  // Toggle time slot active status
  async toggleActive(id: string): Promise<void> {
    await api.patch(`/timeslots/${id}/toggle-active`);
  },

  // Create multiple time slots
  async createBulk(data: BulkCreateTimeSlotsRequest): Promise<{ message: string; timeSlots: TimeSlot[] }> {
    const response = await api.post('/timeslots/bulk', data);
    return response.data;
  },

  // Delete multiple time slots
  async deleteBulk(doctorId: string, startDate: string, endDate: string): Promise<void> {
    await api.delete('/timeslots/bulk', {
      params: { doctorId, startDate, endDate }
    });
  },

  // Get time slots for a doctor
  async getByDoctor(doctorId: string, startDate?: string, endDate?: string): Promise<TimeSlot[]> {
    const response = await api.get(`/timeslots/doctor/${doctorId}`, {
      params: { startDate, endDate }
    });
    return response.data;
  },

  // Get time slots for a specific date
  async getByDate(date: string): Promise<TimeSlot[]> {
    const response = await api.get(`/timeslots/date/${date}`);
    return response.data;
  },

  // Get time slots for a date range
  async getByDateRange(startDate: string, endDate: string): Promise<TimeSlot[]> {
    const response = await api.get('/timeslots/date-range', {
      params: { startDate, endDate }
    });
    return response.data;
  },

  // Get doctor availability
  async getDoctorAvailability(doctorId: string, date: string): Promise<DoctorAvailability> {
    const response = await api.get(`/timeslots/availability/${doctorId}/${date}`);
    return response.data;
  },

  // Get available slots for booking
  async getAvailableSlots(doctorId: string, date: string): Promise<AvailableSlot[]> {
    const response = await api.get(`/timeslots/available-slots/${doctorId}/${date}`);
    return response.data;
  },

  // Check if a slot is available
  async checkAvailability(doctorId: string, date: string, startTime: string, endTime: string): Promise<boolean> {
    const response = await api.get('/timeslots/check-availability', {
      params: { doctorId, date, startTime, endTime }
    });
    return response.data.isAvailable;
  },

  // Get dates with availability
  async getAvailableDates(doctorId: string, startDate: string, endDate: string): Promise<string[]> {
    const response = await api.get(`/timeslots/available-dates/${doctorId}`, {
      params: { startDate, endDate }
    });
    return response.data;
  }
};

export default timeSlotService;
