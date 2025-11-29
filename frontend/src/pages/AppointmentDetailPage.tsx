import React, { useEffect, useState } from 'react';
import {
  Container,
  Typography,
  Box,
  Paper,
  Button,
  CircularProgress,
  Alert,
  Grid,
  Divider,
  Chip,
} from '@mui/material';
import { Edit, ArrowBack, CheckCircle, Cancel, PersonOff } from '@mui/icons-material';
import { useNavigate, useParams } from 'react-router-dom';
import type { Appointment } from '../types/index';
import { appointmentService } from '../services/appointmentService';

const AppointmentDetailPage: React.FC = () => {
  const navigate = useNavigate();
  const { id } = useParams<{ id: string }>();
  const [appointment, setAppointment] = useState<Appointment | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [actionLoading, setActionLoading] = useState(false);

  useEffect(() => {
    if (id) {
      loadAppointment(id);
    }
  }, [id]);

  const loadAppointment = async (appointmentId: string) => {
    try {
      setLoading(true);
      const data = await appointmentService.getById(appointmentId);
      setAppointment(data);
      setError('');
    } catch (err: any) {
      setError(err.response?.data?.message || 'Failed to load appointment details');
    } finally {
      setLoading(false);
    }
  };

  const formatDate = (dateString: string) => {
    return new Date(dateString).toLocaleDateString('en-US', {
      year: 'numeric',
      month: 'long',
      day: 'numeric',
    });
  };

  const getStatusColor = (status: string) => {
    switch (status.toLowerCase()) {
      case 'scheduled':
        return 'primary';
      case 'completed':
        return 'success';
      case 'cancelled':
        return 'error';
      case 'noshow':
        return 'warning';
      default:
        return 'default';
    }
  };

  const handleComplete = async () => {
    if (!id) return;
    try {
      setActionLoading(true);
      await appointmentService.complete(id);
      loadAppointment(id);
    } catch (err: any) {
      setError(err.response?.data?.message || 'Failed to complete appointment');
    } finally {
      setActionLoading(false);
    }
  };

  const handleCancel = async () => {
    if (!id) return;
    try {
      setActionLoading(true);
      await appointmentService.cancel(id);
      loadAppointment(id);
    } catch (err: any) {
      setError(err.response?.data?.message || 'Failed to cancel appointment');
    } finally {
      setActionLoading(false);
    }
  };

  const handleNoShow = async () => {
    if (!id) return;
    try {
      setActionLoading(true);
      await appointmentService.updateStatus(id, 'NoShow');
      loadAppointment(id);
    } catch (err: any) {
      setError(err.response?.data?.message || 'Failed to mark as no-show');
    } finally {
      setActionLoading(false);
    }
  };

  if (loading) {
    return (
      <Box sx={{ display: 'flex', justifyContent: 'center', alignItems: 'center', minHeight: '400px' }}>
        <CircularProgress />
      </Box>
    );
  }

  if (error && !appointment) {
    return (
      <Container maxWidth="lg">
        <Alert severity="error">{error}</Alert>
        <Button startIcon={<ArrowBack />} onClick={() => navigate('/appointments')} sx={{ mt: 2 }}>
          Back to Appointments
        </Button>
      </Container>
    );
  }

  if (!appointment) {
    return (
      <Container maxWidth="lg">
        <Alert severity="error">Appointment not found</Alert>
        <Button startIcon={<ArrowBack />} onClick={() => navigate('/appointments')} sx={{ mt: 2 }}>
          Back to Appointments
        </Button>
      </Container>
    );
  }

  return (
    <Container maxWidth="lg">
      <Box sx={{ mb: 4, display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
        <Typography variant="h4">Appointment Details</Typography>
        <Box sx={{ display: 'flex', gap: 2 }}>
          <Button
            variant="outlined"
            startIcon={<ArrowBack />}
            onClick={() => navigate('/appointments')}
          >
            Back
          </Button>
          {appointment.status === 'Scheduled' && (
            <Button
              variant="contained"
              startIcon={<Edit />}
              onClick={() => navigate(`/appointments/${appointment.id}/edit`)}
            >
              Reschedule
            </Button>
          )}
        </Box>
      </Box>

      {error && (
        <Alert severity="error" sx={{ mb: 2 }}>
          {error}
        </Alert>
      )}

      <Paper sx={{ p: 3, mb: 3 }}>
        <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', mb: 3 }}>
          <Typography variant="h5">Appointment Information</Typography>
          <Chip
            label={appointment.status}
            color={getStatusColor(appointment.status)}
          />
        </Box>

        <Divider sx={{ mb: 3 }} />

        <Grid container spacing={3}>
          <Grid item xs={12} md={6}>
            <Typography variant="subtitle2" color="text.secondary" gutterBottom>
              Patient
            </Typography>
            <Typography variant="body1" sx={{ mb: 2 }}>
              {appointment.patientName}
            </Typography>

            <Typography variant="subtitle2" color="text.secondary" gutterBottom>
              Doctor
            </Typography>
            <Typography variant="body1" sx={{ mb: 2 }}>
              Dr. {appointment.doctorName}
            </Typography>

            <Typography variant="subtitle2" color="text.secondary" gutterBottom>
              Date
            </Typography>
            <Typography variant="body1" sx={{ mb: 2 }}>
              {formatDate(appointment.appointmentDate)}
            </Typography>

            <Typography variant="subtitle2" color="text.secondary" gutterBottom>
              Time
            </Typography>
            <Typography variant="body1" sx={{ mb: 2 }}>
              {appointment.startTime} - {appointment.endTime}
            </Typography>
          </Grid>

          <Grid item xs={12} md={6}>
            <Typography variant="subtitle2" color="text.secondary" gutterBottom>
              Reason for Visit
            </Typography>
            <Typography variant="body1" sx={{ mb: 2 }}>
              {appointment.reasonForVisit}
            </Typography>

            {appointment.notes && (
              <>
                <Typography variant="subtitle2" color="text.secondary" gutterBottom>
                  Notes
                </Typography>
                <Typography variant="body1" sx={{ mb: 2 }}>
                  {appointment.notes}
                </Typography>
              </>
            )}

            <Typography variant="subtitle2" color="text.secondary" gutterBottom>
              Created At
            </Typography>
            <Typography variant="body1" sx={{ mb: 2 }}>
              {new Date(appointment.createdAt).toLocaleString()}
            </Typography>
          </Grid>
        </Grid>

        {appointment.status === 'Scheduled' && (
          <>
            <Divider sx={{ my: 3 }} />
            <Box sx={{ display: 'flex', gap: 2 }}>
              <Button
                variant="contained"
                color="success"
                startIcon={<CheckCircle />}
                onClick={handleComplete}
                disabled={actionLoading}
              >
                Mark as Completed
              </Button>
              <Button
                variant="outlined"
                color="error"
                startIcon={<Cancel />}
                onClick={handleCancel}
                disabled={actionLoading}
              >
                Cancel Appointment
              </Button>
              <Button
                variant="outlined"
                color="warning"
                startIcon={<PersonOff />}
                onClick={handleNoShow}
                disabled={actionLoading}
              >
                Mark as No-Show
              </Button>
            </Box>
          </>
        )}
      </Paper>
    </Container>
  );
};

export default AppointmentDetailPage;
