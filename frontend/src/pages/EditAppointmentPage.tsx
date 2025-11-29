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
  MenuItem,
} from '@mui/material';
import { useNavigate, useParams } from 'react-router-dom';
import { ArrowBack } from '@mui/icons-material';
import type { Appointment, UpdateAppointmentRequest, TimeSlot } from '../types/index';
import { appointmentService } from '../services/appointmentService';

const EditAppointmentPage: React.FC = () => {
  const navigate = useNavigate();
  const { id } = useParams<{ id: string }>();
  const [loading, setLoading] = useState(false);
  const [loadingAppointment, setLoadingAppointment] = useState(true);
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');
  
  const [timeSlots, setTimeSlots] = useState<TimeSlot[]>([]);
  const [loadingSlots, setLoadingSlots] = useState(false);

  const [formData, setFormData] = useState<UpdateAppointmentRequest>({
    appointmentDate: '',
    startTime: '',
    endTime: '',
    reasonForVisit: '',
    notes: '',
  });

  const [originalAppointment, setOriginalAppointment] = useState<Appointment | null>(null);

  useEffect(() => {
    if (id) {
      loadAppointment(id);
    }
  }, [id]);

  useEffect(() => {
    if (originalAppointment && formData.appointmentDate && 
        formData.appointmentDate !== originalAppointment.appointmentDate.split('T')[0]) {
      loadTimeSlots();
    }
  }, [formData.appointmentDate, originalAppointment]);

  const loadAppointment = async (appointmentId: string) => {
    try {
      setLoadingAppointment(true);
      const appointment = await appointmentService.getById(appointmentId);
      
      if (appointment.status !== 'Scheduled') {
        setError('Only scheduled appointments can be rescheduled.');
        setTimeout(() => navigate('/appointments'), 2000);
        return;
      }

      setOriginalAppointment(appointment);
      setFormData({
        appointmentDate: appointment.appointmentDate.split('T')[0],
        startTime: appointment.startTime,
        endTime: appointment.endTime,
        reasonForVisit: appointment.reasonForVisit,
        notes: appointment.notes || '',
      });
    } catch (err: any) {
      setError(err.response?.data?.message || 'Failed to load appointment');
    } finally {
      setLoadingAppointment(false);
    }
  };

  const loadTimeSlots = async () => {
    if (!originalAppointment || !formData.appointmentDate) return;

    try {
      setLoadingSlots(true);
      const slots = await appointmentService.getAvailableTimeSlots(
        originalAppointment.doctorId,
        formData.appointmentDate
      );
      setTimeSlots(slots);
      // Reset time selection when date changes
      setFormData(prev => ({
        ...prev,
        startTime: '',
        endTime: '',
      }));
    } catch (err) {
      console.error('Failed to load time slots:', err);
      setTimeSlots([]);
    } finally {
      setLoadingSlots(false);
    }
  };

  const handleDateChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    setFormData({
      ...formData,
      appointmentDate: e.target.value,
    });
  };

  const handleTimeSlotSelect = (slot: TimeSlot) => {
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
    if (!id) return;

    setError('');
    setSuccess('');
    setLoading(true);

    try {
      await appointmentService.update(id, formData);
      setSuccess('Appointment updated successfully!');
      setTimeout(() => {
        navigate(`/appointments/${id}`);
      }, 1500);
    } catch (err: any) {
      if (err.response?.status === 409) {
        setError('This time slot is no longer available. Please select another slot.');
        if (formData.appointmentDate !== originalAppointment?.appointmentDate.split('T')[0]) {
          loadTimeSlots();
        }
      } else {
        setError(err.response?.data?.message || 'Failed to update appointment');
      }
    } finally {
      setLoading(false);
    }
  };

  const getTodayDate = () => {
    const today = new Date();
    return today.toISOString().split('T')[0];
  };

  if (loadingAppointment) {
    return (
      <Box sx={{ display: 'flex', justifyContent: 'center', alignItems: 'center', minHeight: '400px' }}>
        <CircularProgress />
      </Box>
    );
  }

  if (!originalAppointment) {
    return (
      <Container maxWidth="md">
        <Alert severity="error">Appointment not found or cannot be edited</Alert>
        <Button startIcon={<ArrowBack />} onClick={() => navigate('/appointments')} sx={{ mt: 2 }}>
          Back to Appointments
        </Button>
      </Container>
    );
  }

  return (
    <Container maxWidth="md">
      <Box sx={{ mb: 4, display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
        <Typography variant="h4">Reschedule Appointment</Typography>
        <Button
          variant="outlined"
          startIcon={<ArrowBack />}
          onClick={() => navigate(`/appointments/${id}`)}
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
        <Box sx={{ mb: 3 }}>
          <Typography variant="subtitle2" color="text.secondary">Patient</Typography>
          <Typography variant="body1" gutterBottom>{originalAppointment.patientName}</Typography>
          
          <Typography variant="subtitle2" color="text.secondary" sx={{ mt: 2 }}>Doctor</Typography>
          <Typography variant="body1">Dr. {originalAppointment.doctorName}</Typography>
        </Box>

        <form onSubmit={handleSubmit}>
          <Stack spacing={3}>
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

            {!loadingSlots && timeSlots.length > 0 && (
              <Box>
                <Typography variant="subtitle2" gutterBottom>
                  Available Time Slots
                </Typography>
                <Box sx={{ display: 'flex', flexWrap: 'wrap', gap: 1 }}>
                  {timeSlots.map((slot, index) => (
                    <Button
                      key={index}
                      variant={formData.startTime === slot.startTime ? 'contained' : 'outlined'}
                      size="small"
                      onClick={() => handleTimeSlotSelect(slot)}
                    >
                      {slot.startTime} - {slot.endTime}
                    </Button>
                  ))}
                </Box>
              </Box>
            )}

            {!loadingSlots && timeSlots.length === 0 && 
             formData.appointmentDate !== originalAppointment.appointmentDate.split('T')[0] && (
              <Alert severity="warning">
                No available time slots for the selected date. Please choose another date.
              </Alert>
            )}

            {formData.appointmentDate === originalAppointment.appointmentDate.split('T')[0] && (
              <Alert severity="info">
                Current time slot: {originalAppointment.startTime} - {originalAppointment.endTime}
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
                disabled={loading}
                sx={{ minWidth: 150 }}
              >
                {loading ? <CircularProgress size={24} /> : 'Update Appointment'}
              </Button>
              <Button
                variant="outlined"
                onClick={() => navigate(`/appointments/${id}`)}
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

export default EditAppointmentPage;
