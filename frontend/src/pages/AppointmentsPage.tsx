import { useEffect, useState } from 'react';
import {
  Container,
  Typography,
  Box,
  Button,
  Paper,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  Chip,
  CircularProgress,
  Alert,
  IconButton,
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
  Tabs,
  Tab,
  Card,
  CardContent,
  Tooltip,
  Badge,
} from '@mui/material';
import { 
  CheckCircle, 
  Cancel, 
  EventBusy,
  EventAvailable,
  Schedule,
  Visibility,
  Edit,
} from '@mui/icons-material';
import { useNavigate } from 'react-router-dom';
import type { Appointment } from '../types/index';
import { appointmentService } from '../services/appointmentService';
import { useAuth } from '../contexts/AuthContext';

const AppointmentsPage = () => {
  const navigate = useNavigate();
  const { hasRole } = useAuth();
  const [appointments, setAppointments] = useState<Appointment[]>([]);
  const [filteredAppointments, setFilteredAppointments] = useState<Appointment[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [tabValue, setTabValue] = useState(0);
  const [selectedAppointment, setSelectedAppointment] = useState<Appointment | null>(null);
  const [actionDialog, setActionDialog] = useState<{ open: boolean; action: string }>({ open: false, action: '' });

  useEffect(() => {
    loadAppointments();
  }, []);

  useEffect(() => {
    filterAppointments();
  }, [tabValue, appointments]);

  const loadAppointments = async () => {
    try {
      setLoading(true);
      const data = await appointmentService.getAll();
      setAppointments(data);
      setError('');
    } catch (err: any) {
      setError(err.response?.data?.message || 'Failed to load appointments');
    } finally {
      setLoading(false);
    }
  };

  const filterAppointments = () => {
    const today = new Date().toISOString().split('T')[0];
    
    switch (tabValue) {
      case 0: // All
        setFilteredAppointments(appointments);
        break;
      case 1: // Today
        setFilteredAppointments(appointments.filter(a => a.appointmentDate.split('T')[0] === today));
        break;
      case 2: // Upcoming
        setFilteredAppointments(appointments.filter(a => 
          a.appointmentDate.split('T')[0] >= today && a.status === 'Scheduled'
        ));
        break;
      case 3: // Completed
        setFilteredAppointments(appointments.filter(a => a.status === 'Completed'));
        break;
      default:
        setFilteredAppointments(appointments);
    }
  };

  const handleAction = async () => {
    if (!selectedAppointment) return;

    try {
      switch (actionDialog.action) {
        case 'complete':
          await appointmentService.complete(selectedAppointment.id);
          break;
        case 'cancel':
          await appointmentService.cancel(selectedAppointment.id);
          break;
        case 'no-show':
          await appointmentService.markNoShow(selectedAppointment.id);
          break;
      }
      setActionDialog({ open: false, action: '' });
      setSelectedAppointment(null);
      loadAppointments();
    } catch (err: any) {
      setError(err.response?.data?.message || `Failed to ${actionDialog.action} appointment`);
    }
  };

  const openActionDialog = (appointment: Appointment, action: string) => {
    setSelectedAppointment(appointment);
    setActionDialog({ open: true, action });
  };

  const formatDate = (dateString: string) => {
    return new Date(dateString).toLocaleDateString();
  };

  const formatTime = (timeString: string) => {
    // Handle TimeSpan format "HH:mm:ss"
    const parts = timeString.split(':');
    if (parts.length >= 2) {
      const hours = parseInt(parts[0]);
      const minutes = parts[1];
      const ampm = hours >= 12 ? 'PM' : 'AM';
      const displayHours = hours % 12 || 12;
      return `${displayHours}:${minutes} ${ampm}`;
    }
    return timeString;
  };

  if (loading) {
    return (
      <Box sx={{ display: 'flex', justifyContent: 'center', alignItems: 'center', minHeight: '400px' }}>
        <CircularProgress />
      </Box>
    );
  }

  const tabCounts = {
    all: appointments.length,
    today: appointments.filter(a => a.appointmentDate.split('T')[0] === new Date().toISOString().split('T')[0]).length,
    upcoming: appointments.filter(a => a.appointmentDate.split('T')[0] >= new Date().toISOString().split('T')[0] && a.status === 'Scheduled').length,
    completed: appointments.filter(a => a.status === 'Completed').length,
  };

  return (
    <Container maxWidth="xl">
      <Box sx={{ mb: 4 }}>
        <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', flexWrap: 'wrap', gap: 2, mb: 3 }}>
          <Box>
            <Typography variant="h4" sx={{ fontWeight: 700, mb: 0.5 }}>
              Appointment Scheduler
            </Typography>
            <Typography variant="body2" color="text.secondary">
              Manage and track all patient appointments
            </Typography>
          </Box>
          {(hasRole('Nurse') || hasRole('SuperUser')) && (
            <Button
              variant="contained"
              startIcon={<EventAvailable />}
              onClick={() => navigate('/appointments/book')}
              sx={{
                py: 1.5,
                px: 3,
                borderRadius: 2,
                background: 'linear-gradient(135deg, #667eea 0%, #764ba2 100%)',
                boxShadow: '0 4px 15px rgba(102, 126, 234, 0.4)',
                '&:hover': {
                  boxShadow: '0 6px 20px rgba(102, 126, 234, 0.5)',
                  transform: 'translateY(-2px)',
                },
              }}
            >
              Book Appointment
            </Button>
          )}
        </Box>

        <Card sx={{ mb: 3, borderRadius: 3 }}>
          <CardContent sx={{ p: 0 }}>
            <Tabs 
              value={tabValue} 
              onChange={(_e, newValue) => setTabValue(newValue)}
              sx={{
                '& .MuiTab-root': {
                  minHeight: '64px',
                  fontWeight: 500,
                  fontSize: '0.95rem',
                },
                '& .Mui-selected': {
                  fontWeight: 600,
                },
              }}
            >
              <Tab 
                label={
                  <Box sx={{ display: 'flex', alignItems: 'center', gap: 1 }}>
                    <span>All</span>
                    <Badge 
                      badgeContent={tabCounts.all} 
                      color="primary"
                      sx={{
                        '& .MuiBadge-badge': {
                          position: 'relative',
                          transform: 'none',
                        },
                      }}
                    />
                  </Box>
                } 
              />
              <Tab 
                label={
                  <Box sx={{ display: 'flex', alignItems: 'center', gap: 1 }}>
                    <Schedule fontSize="small" />
                    <span>Today</span>
                    <Badge 
                      badgeContent={tabCounts.today} 
                      color="info"
                      sx={{
                        '& .MuiBadge-badge': {
                          position: 'relative',
                          transform: 'none',
                        },
                      }}
                    />
                  </Box>
                } 
              />
              <Tab 
                label={
                  <Box sx={{ display: 'flex', alignItems: 'center', gap: 1 }}>
                    <span>Upcoming</span>
                    <Badge 
                      badgeContent={tabCounts.upcoming} 
                      color="success"
                      sx={{
                        '& .MuiBadge-badge': {
                          position: 'relative',
                          transform: 'none',
                        },
                      }}
                    />
                  </Box>
                } 
              />
              <Tab 
                label={
                  <Box sx={{ display: 'flex', alignItems: 'center', gap: 1 }}>
                    <CheckCircle fontSize="small" />
                    <span>Completed</span>
                    <Badge 
                      badgeContent={tabCounts.completed} 
                      sx={{
                        '& .MuiBadge-badge': {
                          position: 'relative',
                          transform: 'none',
                          bgcolor: 'rgba(16, 185, 129, 0.2)',
                          color: '#059669',
                        },
                      }}
                    />
                  </Box>
                } 
              />
            </Tabs>
          </CardContent>
        </Card>
      </Box>

      {error && (
        <Alert 
          severity="error" 
          sx={{ 
            mb: 3, 
            borderRadius: 2,
            border: '1px solid',
            borderColor: 'error.light',
          }}
        >
          {error}
        </Alert>
      )}

      <TableContainer component={Paper} sx={{ borderRadius: 3, boxShadow: '0 1px 3px 0 rgb(0 0 0 / 0.1)' }}>
        <Table>
          <TableHead>
            <TableRow>
              <TableCell sx={{ fontWeight: 600, fontSize: '0.875rem' }}>Date</TableCell>
              <TableCell sx={{ fontWeight: 600, fontSize: '0.875rem' }}>Time</TableCell>
              <TableCell sx={{ fontWeight: 600, fontSize: '0.875rem' }}>Patient</TableCell>
              <TableCell sx={{ fontWeight: 600, fontSize: '0.875rem' }}>Doctor</TableCell>
              <TableCell sx={{ fontWeight: 600, fontSize: '0.875rem' }}>Reason</TableCell>
              <TableCell sx={{ fontWeight: 600, fontSize: '0.875rem' }}>Status</TableCell>
              <TableCell align="right" sx={{ fontWeight: 600, fontSize: '0.875rem' }}>Actions</TableCell>
            </TableRow>
          </TableHead>
          <TableBody>
            {filteredAppointments.length === 0 ? (
              <TableRow>
                <TableCell colSpan={7} align="center" sx={{ py: 8 }}>
                  <Box>
                    <EventAvailable sx={{ fontSize: 64, color: 'text.disabled', mb: 2 }} />
                    <Typography variant="h6" color="text.secondary" gutterBottom>
                      No appointments found
                    </Typography>
                    <Typography variant="body2" color="text.secondary">
                      {tabValue === 0 && 'Start by booking your first appointment'}
                      {tabValue === 1 && 'No appointments scheduled for today'}
                      {tabValue === 2 && 'No upcoming appointments'}
                      {tabValue === 3 && 'No completed appointments'}
                    </Typography>
                  </Box>
                </TableCell>
              </TableRow>
            ) : (
              filteredAppointments.map((appointment) => (
                <TableRow 
                  key={appointment.id}
                  sx={{
                    '&:hover': {
                      backgroundColor: 'rgba(102, 126, 234, 0.04)',
                    },
                    transition: 'background-color 0.2s',
                  }}
                >
                  <TableCell>
                    <Box sx={{ display: 'flex', alignItems: 'center', gap: 1 }}>
                      <Schedule fontSize="small" color="action" />
                      <Typography variant="body2" sx={{ fontWeight: 500 }}>
                        {formatDate(appointment.appointmentDate)}
                      </Typography>
                    </Box>
                  </TableCell>
                  <TableCell>
                    <Chip
                      label={`${formatTime(appointment.startTime)} - ${formatTime(appointment.endTime)}`}
                      size="small"
                      sx={{
                        backgroundColor: 'rgba(102, 126, 234, 0.1)',
                        color: '#667eea',
                        fontWeight: 500,
                        fontSize: '0.75rem',
                      }}
                    />
                  </TableCell>
                  <TableCell>
                    <Typography variant="body2" sx={{ fontWeight: 500 }}>
                      {appointment.patientName}
                    </Typography>
                  </TableCell>
                  <TableCell>
                    <Typography variant="body2">
                      {appointment.doctorName}
                    </Typography>
                  </TableCell>
                  <TableCell>
                    <Typography variant="body2" sx={{ maxWidth: 200, overflow: 'hidden', textOverflow: 'ellipsis', whiteSpace: 'nowrap' }}>
                      {appointment.reasonForVisit}
                    </Typography>
                  </TableCell>
                  <TableCell>
                    <Chip 
                      label={appointment.status} 
                      size="small"
                      sx={{
                        backgroundColor: 
                          appointment.status === 'Scheduled' ? 'rgba(59, 130, 246, 0.1)' :
                          appointment.status === 'Completed' ? 'rgba(16, 185, 129, 0.1)' :
                          appointment.status === 'Cancelled' ? 'rgba(239, 68, 68, 0.1)' :
                          'rgba(245, 158, 11, 0.1)',
                        color: 
                          appointment.status === 'Scheduled' ? '#2563eb' :
                          appointment.status === 'Completed' ? '#059669' :
                          appointment.status === 'Cancelled' ? '#dc2626' :
                          '#d97706',
                        fontWeight: 500,
                        fontSize: '0.75rem',
                      }}
                    />
                  </TableCell>
                  <TableCell align="right">
                    <Box sx={{ display: 'flex', gap: 0.5, justifyContent: 'flex-end' }}>
                      <Tooltip title="View Details">
                        <IconButton
                          size="small"
                          onClick={() => navigate(`/appointments/${appointment.id}`)}
                          sx={{
                            color: '#3b82f6',
                            '&:hover': {
                              backgroundColor: 'rgba(59, 130, 246, 0.1)',
                            },
                          }}
                        >
                          <Visibility fontSize="small" />
                        </IconButton>
                      </Tooltip>
                      {appointment.status === 'Scheduled' && (
                        <>
                          <Tooltip title="Edit">
                            <IconButton
                              size="small"
                              onClick={() => navigate(`/appointments/${appointment.id}/edit`)}
                              sx={{
                                color: '#10b981',
                                '&:hover': {
                                  backgroundColor: 'rgba(16, 185, 129, 0.1)',
                                },
                              }}
                            >
                              <Edit fontSize="small" />
                            </IconButton>
                          </Tooltip>
                          {(hasRole('Doctor') || hasRole('SuperUser')) && (
                            <Tooltip title="Complete">
                              <IconButton
                                size="small"
                                onClick={() => openActionDialog(appointment, 'complete')}
                                sx={{
                                  color: '#10b981',
                                  '&:hover': {
                                    backgroundColor: 'rgba(16, 185, 129, 0.1)',
                                  },
                                }}
                              >
                                <CheckCircle fontSize="small" />
                              </IconButton>
                            </Tooltip>
                          )}
                          {(hasRole('Nurse') || hasRole('Doctor') || hasRole('SuperUser')) && (
                            <>
                              <Tooltip title="Cancel">
                                <IconButton
                                  size="small"
                                  onClick={() => openActionDialog(appointment, 'cancel')}
                                  sx={{
                                    color: '#ef4444',
                                    '&:hover': {
                                      backgroundColor: 'rgba(239, 68, 68, 0.1)',
                                    },
                                  }}
                                >
                                  <Cancel fontSize="small" />
                                </IconButton>
                              </Tooltip>
                              <Tooltip title="Mark No-Show">
                                <IconButton
                                  size="small"
                                  onClick={() => openActionDialog(appointment, 'no-show')}
                                  sx={{
                                    color: '#f59e0b',
                                    '&:hover': {
                                      backgroundColor: 'rgba(245, 158, 11, 0.1)',
                                    },
                                  }}
                                >
                                  <EventBusy fontSize="small" />
                                </IconButton>
                              </Tooltip>
                            </>
                          )}
                        </>
                      )}
                    </Box>
                  </TableCell>
                </TableRow>
              ))
            )}
          </TableBody>
        </Table>
      </TableContainer>

      <Dialog 
        open={actionDialog.open} 
        onClose={() => setActionDialog({ open: false, action: '' })}
        PaperProps={{
          sx: {
            borderRadius: 3,
            minWidth: '400px',
          },
        }}
      >
        <DialogTitle sx={{ pb: 1 }}>
          <Typography variant="h6" sx={{ fontWeight: 600 }}>
            Confirm {actionDialog.action === 'complete' ? 'Completion' : actionDialog.action === 'cancel' ? 'Cancellation' : 'No-Show'}
          </Typography>
        </DialogTitle>
        <DialogContent>
          <Alert 
            severity={actionDialog.action === 'complete' ? 'success' : 'warning'} 
            sx={{ mb: 2, borderRadius: 2 }}
          >
            {actionDialog.action === 'complete' && 'Mark this appointment as completed'}
            {actionDialog.action === 'cancel' && 'This will cancel the appointment'}
            {actionDialog.action === 'no-show' && 'Mark patient as no-show'}
          </Alert>
          <Typography>
            Are you sure you want to {actionDialog.action} this appointment for{' '}
            <strong>{selectedAppointment?.patientName}</strong>?
          </Typography>
        </DialogContent>
        <DialogActions sx={{ px: 3, pb: 2.5 }}>
          <Button 
            onClick={() => setActionDialog({ open: false, action: '' })}
            variant="outlined"
            sx={{ borderRadius: 2 }}
          >
            Cancel
          </Button>
          <Button 
            onClick={handleAction} 
            variant="contained" 
            sx={{ 
              borderRadius: 2,
              background: actionDialog.action === 'complete' 
                ? 'linear-gradient(135deg, #10b981 0%, #059669 100%)'
                : actionDialog.action === 'cancel'
                ? 'linear-gradient(135deg, #ef4444 0%, #dc2626 100%)'
                : 'linear-gradient(135deg, #f59e0b 0%, #d97706 100%)',
              boxShadow: actionDialog.action === 'complete' 
                ? '0 4px 15px rgba(16, 185, 129, 0.4)'
                : '0 4px 15px rgba(239, 68, 68, 0.4)',
            }}
          >
            Confirm
          </Button>
        </DialogActions>
      </Dialog>
    </Container>
  );
};

export default AppointmentsPage;
