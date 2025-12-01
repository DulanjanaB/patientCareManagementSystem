import React, { useEffect, useState } from 'react';
import {
  Container,
  Typography,
  Box,
  Paper,
  TextField,
  Button,
  Alert,
  CircularProgress,
  Stack,
  Autocomplete,
  MenuItem,
  InputAdornment,
} from '@mui/material';
import { useNavigate } from 'react-router-dom';
import { ArrowBack, Search } from '@mui/icons-material';
import type { Patient, Doctor, CreateAppointmentRequest, TimeSlot } from '../types/index';
import { patientService } from '../services/patientService';
import { appointmentService } from '../services/appointmentService';
import timeSlotService, { type AvailableSlot } from '../services/timeSlotService';

const BookAppointmentPage: React.FC = () => {
  const navigate = useNavigate();
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');
  
  const [patients, setPatients] = useState<Patient[]>([]);
  const [doctors, setDoctors] = useState<Doctor[]>([]);
  const [availableSlots, setAvailableSlots] = useState<AvailableSlot[]>([]);
  const [loadingSlots, setLoadingSlots] = useState(false);

  const [formData, setFormData] = useState<CreateAppointmentRequest>({
    patientId: '',
    doctorId: '',
    appointmentDate: '',
    startTime: '',
    endTime: '',
    reasonForVisit: '',
    notes: '',
  });

  const [selectedPatient, setSelectedPatient] = useState<Patient | null>(null);
  const [selectedDoctor, setSelectedDoctor] = useState<Doctor | null>(null);

  useEffect(() => {
    loadPatients();
    loadDoctors();
  }, []);

  useEffect(() => {
    if (formData.doctorId && formData.appointmentDate) {
      loadTimeSlots();
    }
  }, [formData.doctorId, formData.appointmentDate]);

  const loadPatients = async () => {
    try {
      const data = await patientService.getAll();
      setPatients(data);
    } catch (err) {
      console.error('Failed to load patients:', err);
    }
  };

  const loadDoctors = async () => {
    try {
      const data = await appointmentService.getDoctors();
      setDoctors(data);
    } catch (err) {
      console.error('Failed to load doctors:', err);
    }
  };

  const loadTimeSlots = async () => {
    if (!formData.doctorId || !formData.appointmentDate) return;

    try {
      setLoadingSlots(true);
      const slots = await timeSlotService.getAvailableSlots(
        formData.doctorId,
        formData.appointmentDate
      );
      // Filter to only show available slots
      const onlyAvailable = slots.filter(slot => slot.isAvailable);
      setAvailableSlots(onlyAvailable);
    } catch (err) {
      console.error('Failed to load time slots:', err);
      setAvailableSlots([]);
    } finally {
      setLoadingSlots(false);
    }
  };

  const handlePatientChange = (_event: any, value: Patient | null) => {
    setSelectedPatient(value);
    setFormData({
      ...formData,
      patientId: value?.id || '',
    });
  };

  const handleDoctorChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const doctorId = e.target.value;
    const doctor = doctors.find((d) => d.id === doctorId);
    setSelectedDoctor(doctor || null);
    setFormData({
      ...formData,
      doctorId: doctorId,
      startTime: '',
      endTime: '',
    });
  };

  const handleDateChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    setFormData({
      ...formData,
      appointmentDate: e.target.value,
      startTime: '',
      endTime: '',
    });
  };

  const handleTimeSlotSelect = (slot: AvailableSlot) => {
    setFormData({
      ...formData,
      startTime: slot.startTime,
      endTime: slot.endTime,
    });
  };

  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    setFormData({
      ...formData,
      [e.target.name]: e.target.value,
    });
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');
    setSuccess('');
    setLoading(true);

    try {
      await appointmentService.create(formData);
      setSuccess('Appointment booked successfully!');
      setTimeout(() => {
        navigate('/appointments');
      }, 1500);
    } catch (err: any) {
      if (err.response?.status === 409) {
        setError('This time slot is no longer available. Please select another slot.');
        loadTimeSlots(); // Refresh time slots
      } else {
        setError(err.response?.data?.message || 'Failed to book appointment');
      }
    } finally {
      setLoading(false);
    }
  };

  const getTodayDate = () => {
    const today = new Date();
    return today.toISOString().split('T')[0];
  };

  return (
    <Container maxWidth="md">
      <Box sx={{ mb: 4, display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
        <Typography variant="h4">Book Appointment</Typography>
        <Button
          variant="outlined"
          startIcon={<ArrowBack />}
          onClick={() => navigate('/appointments')}
        >
          Back
        </Button>
      </Box>

      {error && (
        <Alert severity="error" sx={{ mb: 2 }}>
          {error}
        </Alert>
      )}

      {success && (
        <Alert severity="success" sx={{ mb: 2 }}>
          {success}
        </Alert>
      )}

      <Paper sx={{ p: 3 }}>
        <form onSubmit={handleSubmit}>
          <Stack spacing={3}>
            <Autocomplete
              options={patients}
              getOptionLabel={(option) => `${option.firstName} ${option.lastName} (${option.nationalId})`}
              value={selectedPatient}
              onChange={handlePatientChange}
              renderInput={(params) => (
                <TextField
                  {...params}
                  label="Select Patient"
                  required
                  InputProps={{
                    ...params.InputProps,
                    startAdornment: (
                      <InputAdornment position="start">
                        <Search />
                      </InputAdornment>
                    ),
                  }}
                />
              )}
            />

            <TextField
              label="Select Doctor"
              name="doctorId"
              select
              fullWidth
              required
              value={formData.doctorId}
              onChange={handleDoctorChange}
            >
              {doctors.map((doctor) => (
                <MenuItem key={doctor.id} value={doctor.id}>
                  Dr. {doctor.firstName} {doctor.lastName}
                </MenuItem>
              ))}
            </TextField>

            <TextField
              label="Appointment Date"
              name="appointmentDate"
              type="date"
              fullWidth
              required
              InputLabelProps={{ shrink: true }}
              inputProps={{ min: getTodayDate() }}
              value={formData.appointmentDate}
              onChange={handleDateChange}
            />

            {loadingSlots && (
              <Box sx={{ display: 'flex', justifyContent: 'center', py: 2 }}>
                <CircularProgress size={30} />
              </Box>
            )}

            {!loadingSlots && availableSlots.length > 0 && (
              <Box>
                <Typography variant="subtitle2" gutterBottom>
                  Available Time Slots
                </Typography>
                <Typography variant="caption" color="text.secondary" sx={{ display: 'block', mb: 1 }}>
                  Select a time slot for the appointment
                </Typography>
                <Box sx={{ display: 'flex', flexWrap: 'wrap', gap: 1 }}>
                  {availableSlots.map((slot, index) => (
                    <Button
                      key={index}
                      variant={formData.startTime === slot.startTime ? 'contained' : 'outlined'}
                      size="small"
                      onClick={() => handleTimeSlotSelect(slot)}
                      sx={{
                        minWidth: '120px',
                        fontWeight: formData.startTime === slot.startTime ? 600 : 400,
                      }}
                    >
                      {slot.time}
                    </Button>
                  ))}
                </Box>
              </Box>
            )}

            {!loadingSlots && formData.doctorId && formData.appointmentDate && availableSlots.length === 0 && (
              <Alert severity="warning">
                No available time slots for the selected date. The doctor may not have set up availability for this day, or all slots are booked. Please choose another date or contact the administrator.
              </Alert>
            )}

            <TextField
              label="Reason for Visit"
              name="reasonForVisit"
              fullWidth
              required
              multiline
              rows={2}
              value={formData.reasonForVisit}
              onChange={handleChange}
            />

            <TextField
              label="Notes (Optional)"
              name="notes"
              fullWidth
              multiline
              rows={2}
              value={formData.notes}
              onChange={handleChange}
            />

            <Box sx={{ display: 'flex', gap: 2 }}>
              <Button
                type="submit"
                variant="contained"
                disabled={loading || !formData.startTime}
                sx={{ minWidth: 150 }}
              >
                {loading ? <CircularProgress size={24} /> : 'Book Appointment'}
              </Button>
              <Button
                variant="outlined"
                onClick={() => navigate('/appointments')}
                disabled={loading}
              >
                Cancel
              </Button>
            </Box>
          </Stack>
        </form>
      </Paper>
    </Container>
  );
};

export default BookAppointmentPage;
