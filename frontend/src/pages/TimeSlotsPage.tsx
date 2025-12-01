import React, { useState, useEffect } from 'react';
import {
  Container,
  Typography,
  Box,
  Paper,
  Button,
  Alert,
  CircularProgress,
  Grid,
  Card,
  CardContent,
  CardActions,
  Chip,
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
  TextField,
  MenuItem,
  Stack,
  IconButton,
  Tooltip,
  FormControl,
  InputLabel,
  Select,
  Divider,
} from '@mui/material';
import {
  Add as AddIcon,
  CalendarMonth as CalendarIcon,
  AccessTime as TimeIcon,
  Delete as DeleteIcon,
  Edit as EditIcon,
  PowerSettingsNew as ToggleIcon,
  ContentCopy as CopyIcon,
  Event as EventIcon,
  Refresh as RefreshIcon,
} from '@mui/icons-material';
import timeSlotService, { type TimeSlot } from '../services/timeSlotService';
import { appointmentService } from '../services/appointmentService';

interface Doctor {
  id: string;
  firstName: string;
  lastName: string;
}

const TimeSlotsPage: React.FC = () => {
  const [timeSlots, setTimeSlots] = useState<TimeSlot[]>([]);
  const [doctors, setDoctors] = useState<Doctor[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [success, setSuccess] = useState<string | null>(null);
  const [selectedDoctor, setSelectedDoctor] = useState<string>('');
  const [startDate, setStartDate] = useState<string>(
    new Date().toISOString().split('T')[0]
  );
  const [endDate, setEndDate] = useState<string>(
    new Date(Date.now() + 30 * 24 * 60 * 60 * 1000).toISOString().split('T')[0]
  );
  const [openCreateDialog, setOpenCreateDialog] = useState(false);
  const [openEditDialog, setOpenEditDialog] = useState(false);
  const [openBulkDialog, setOpenBulkDialog] = useState(false);
  const [openDeleteDialog, setOpenDeleteDialog] = useState(false);
  const [editingSlot, setEditingSlot] = useState<TimeSlot | null>(null);
  const [deletingSlot, setDeletingSlot] = useState<TimeSlot | null>(null);

  useEffect(() => {
    fetchDoctors();
  }, []);

  useEffect(() => {
    if (selectedDoctor) {
      fetchTimeSlots();
    } else {
      setLoading(false);
    }
  }, [selectedDoctor, startDate, endDate]);

  const fetchDoctors = async () => {
    try {
      const data = await appointmentService.getDoctors();
      setDoctors(data);
      if (data.length > 0) {
        setSelectedDoctor(data[0].id);
      }
    } catch (err: any) {
      setError(err.response?.data?.message || 'Failed to fetch doctors');
      setLoading(false);
    }
  };

  const fetchTimeSlots = async () => {
    if (!selectedDoctor) return;

    setLoading(true);
    try {
      const data = await timeSlotService.getByDoctor(selectedDoctor, startDate, endDate);
      setTimeSlots(data);
      setError(null);
    } catch (err: any) {
      setError(err.response?.data?.message || 'Failed to fetch time slots');
    } finally {
      setLoading(false);
    }
  };

  const handleDeleteClick = (slot: TimeSlot) => {
    setDeletingSlot(slot);
    setOpenDeleteDialog(true);
  };

  const handleDeleteConfirm = async () => {
    if (!deletingSlot) return;

    try {
      await timeSlotService.delete(deletingSlot.id);
      setTimeSlots(timeSlots.filter((ts) => ts.id !== deletingSlot.id));
      setSuccess('Time slot deleted successfully');
      setTimeout(() => setSuccess(null), 3000);
    } catch (err: any) {
      setError(err.response?.data?.message || 'Failed to delete time slot');
      setTimeout(() => setError(null), 5000);
    } finally {
      setOpenDeleteDialog(false);
      setDeletingSlot(null);
    }
  };

  const handleToggleActive = async (id: string) => {
    try {
      await timeSlotService.toggleActive(id);
      await fetchTimeSlots();
      setSuccess('Time slot status updated successfully');
      setTimeout(() => setSuccess(null), 3000);
    } catch (err: any) {
      setError(err.response?.data?.message || 'Failed to update time slot status');
      setTimeout(() => setError(null), 5000);
    }
  };

  const handleEdit = (slot: TimeSlot) => {
    setEditingSlot(slot);
    setOpenEditDialog(true);
  };

  const formatTime = (timeString: string) => {
    if (!timeString) return '';
    const [hours, minutes] = timeString.split(':');
    const hour = parseInt(hours);
    const ampm = hour >= 12 ? 'PM' : 'AM';
    const displayHour = hour > 12 ? hour - 12 : hour === 0 ? 12 : hour;
    return `${displayHour}:${minutes} ${ampm}`;
  };

  const formatDate = (dateString: string) => {
    return new Date(dateString).toLocaleDateString('en-US', {
      weekday: 'long',
      year: 'numeric',
      month: 'long',
      day: 'numeric',
    });
  };

  const groupByDate = () => {
    const grouped: { [key: string]: TimeSlot[] } = {};
    timeSlots.forEach((slot) => {
      const date = slot.date.split('T')[0];
      if (!grouped[date]) {
        grouped[date] = [];
      }
      grouped[date].push(slot);
    });
    return Object.keys(grouped)
      .sort()
      .reduce((acc, key) => {
        acc[key] = grouped[key].sort((a, b) => a.startTime.localeCompare(b.startTime));
        return acc;
      }, {} as { [key: string]: TimeSlot[] });
  };

  const getDoctorName = () => {
    const doctor = doctors.find((d) => d.id === selectedDoctor);
    return doctor ? `Dr. ${doctor.firstName} ${doctor.lastName}` : '';
  };

  const groupedSlots = groupByDate();

  return (
    <Container maxWidth="xl">
      <Box sx={{ mb: 4 }}>
        <Typography variant="h4" gutterBottom sx={{ fontWeight: 700 }}>
          Time Slot Management
        </Typography>
        <Typography variant="body1" color="text.secondary">
          Create and manage doctor availability schedules for appointments
        </Typography>
      </Box>

      {error && (
        <Alert severity="error" sx={{ mb: 3 }} onClose={() => setError(null)}>
          {error}
        </Alert>
      )}

      {success && (
        <Alert severity="success" sx={{ mb: 3 }} onClose={() => setSuccess(null)}>
          {success}
        </Alert>
      )}

      <Paper sx={{ p: 3, mb: 3 }}>
        <Grid container spacing={3} alignItems="center">
          <Grid item xs={12} md={3}>
            <FormControl fullWidth>
              <InputLabel>Select Doctor</InputLabel>
              <Select
                value={selectedDoctor}
                label="Select Doctor"
                onChange={(e) => setSelectedDoctor(e.target.value)}
              >
                {doctors.map((doctor) => (
                  <MenuItem key={doctor.id} value={doctor.id}>
                    Dr. {doctor.firstName} {doctor.lastName}
                  </MenuItem>
                ))}
              </Select>
            </FormControl>
          </Grid>
          <Grid item xs={12} md={3}>
            <TextField
              fullWidth
              label="Start Date"
              type="date"
              value={startDate}
              onChange={(e) => setStartDate(e.target.value)}
              InputLabelProps={{ shrink: true }}
            />
          </Grid>
          <Grid item xs={12} md={3}>
            <TextField
              fullWidth
              label="End Date"
              type="date"
              value={endDate}
              onChange={(e) => setEndDate(e.target.value)}
              InputLabelProps={{ shrink: true }}
              inputProps={{ min: startDate }}
            />
          </Grid>
          <Grid item xs={12} md={3}>
            <Stack direction="row" spacing={1}>
              <Tooltip title="Create a single time slot">
                <Button
                  variant="contained"
                  startIcon={<AddIcon />}
                  onClick={() => setOpenCreateDialog(true)}
                  disabled={!selectedDoctor}
                  sx={{ flex: 1 }}
                >
                  Create
                </Button>
              </Tooltip>
              <Tooltip title="Create multiple slots at once">
                <Button
                  variant="outlined"
                  startIcon={<CopyIcon />}
                  onClick={() => setOpenBulkDialog(true)}
                  disabled={!selectedDoctor}
                  sx={{ flex: 1 }}
                >
                  Bulk
                </Button>
              </Tooltip>
              <Tooltip title="Refresh time slots">
                <IconButton
                  color="primary"
                  onClick={fetchTimeSlots}
                  disabled={!selectedDoctor || loading}
                >
                  <RefreshIcon />
                </IconButton>
              </Tooltip>
            </Stack>
          </Grid>
        </Grid>
      </Paper>

      {selectedDoctor && timeSlots.length > 0 && (
        <Grid container spacing={3} sx={{ mb: 3 }}>
          <Grid item xs={12} sm={6} md={3}>
            <Paper sx={{ p: 3 }}>
              <Typography variant="caption" color="text.secondary" gutterBottom>
                Total Slots
              </Typography>
              <Typography variant="h4" color="primary">
                {timeSlots.length}
              </Typography>
            </Paper>
          </Grid>
          <Grid item xs={12} sm={6} md={3}>
            <Paper sx={{ p: 3 }}>
              <Typography variant="caption" color="text.secondary" gutterBottom>
                Active Slots
              </Typography>
              <Typography variant="h4" color="success.main">
                {timeSlots.filter((s) => s.isActive).length}
              </Typography>
            </Paper>
          </Grid>
          <Grid item xs={12} sm={6} md={3}>
            <Paper sx={{ p: 3 }}>
              <Typography variant="caption" color="text.secondary" gutterBottom>
                Total Capacity
              </Typography>
              <Typography variant="h4" color="info.main">
                {timeSlots.reduce((sum, slot) => sum + slot.maxAppointments, 0)}
              </Typography>
            </Paper>
          </Grid>
          <Grid item xs={12} sm={6} md={3}>
            <Paper sx={{ p: 3 }}>
              <Typography variant="caption" color="text.secondary" gutterBottom>
                Booked
              </Typography>
              <Typography variant="h4" color="warning.main">
                {timeSlots.reduce((sum, slot) => sum + slot.bookedAppointments, 0)}
              </Typography>
            </Paper>
          </Grid>
        </Grid>
      )}

      {loading ? (
        <Box sx={{ display: 'flex', justifyContent: 'center', py: 8 }}>
          <CircularProgress />
        </Box>
      ) : !selectedDoctor ? (
        <Paper sx={{ p: 8, textAlign: 'center' }}>
          <CalendarIcon sx={{ fontSize: 80, color: 'action.disabled', mb: 2 }} />
          <Typography variant="h6" gutterBottom>
            Select a Doctor
          </Typography>
          <Typography color="text.secondary">
            Choose a doctor from the dropdown to view and manage their time slots
          </Typography>
        </Paper>
      ) : timeSlots.length === 0 ? (
        <Paper sx={{ p: 8, textAlign: 'center' }}>
          <EventIcon sx={{ fontSize: 80, color: 'action.disabled', mb: 2 }} />
          <Typography variant="h6" gutterBottom>
            No Time Slots Found
          </Typography>
          <Typography color="text.secondary" sx={{ mb: 3 }}>
            {getDoctorName()} has no time slots for the selected date range
          </Typography>
          <Button
            variant="contained"
            startIcon={<AddIcon />}
            onClick={() => setOpenCreateDialog(true)}
          >
            Create First Time Slot
          </Button>
        </Paper>
      ) : (
        <Stack spacing={3}>
          {Object.entries(groupedSlots).map(([date, slots]) => (
            <Paper key={date} sx={{ overflow: 'hidden' }}>
              <Box
                sx={{
                  bgcolor: 'primary.main',
                  color: 'primary.contrastText',
                  px: 3,
                  py: 2,
                }}
              >
                <Typography variant="h6" sx={{ fontWeight: 600 }}>
                  {formatDate(date)}
                </Typography>
              </Box>
              <Grid container spacing={2} sx={{ p: 3 }}>
                {slots.map((slot) => (
                  <Grid item xs={12} sm={6} md={4} lg={3} key={slot.id}>
                    <Card
                      variant="outlined"
                      sx={{
                        height: '100%',
                        transition: 'all 0.2s',
                        '&:hover': {
                          boxShadow: 4,
                          transform: 'translateY(-4px)',
                        },
                      }}
                    >
                      <CardContent>
                        <Stack spacing={2}>
                          <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
                            <Chip
                              label={slot.isActive ? 'Active' : 'Inactive'}
                              size="small"
                              color={slot.isActive ? 'success' : 'default'}
                            />
                            <Chip
                              label={`${slot.slotDuration} min`}
                              size="small"
                              variant="outlined"
                            />
                          </Box>

                          <Box>
                            <Box sx={{ display: 'flex', alignItems: 'center', mb: 1 }}>
                              <TimeIcon sx={{ fontSize: 20, mr: 1, color: 'primary.main' }} />
                              <Typography variant="h6">
                                {formatTime(slot.startTime)} - {formatTime(slot.endTime)}
                              </Typography>
                            </Box>
                          </Box>

                          <Divider />

                          <Box>
                            <Typography variant="caption" color="text.secondary" gutterBottom>
                              Capacity
                            </Typography>
                            <Box sx={{ display: 'flex', alignItems: 'baseline', gap: 1 }}>
                              <Typography variant="h4" color="primary">
                                {slot.availableSlots}
                              </Typography>
                              <Typography variant="body2" color="text.secondary">
                                / {slot.maxAppointments} available
                              </Typography>
                            </Box>
                            {slot.bookedAppointments > 0 && (
                              <Typography variant="caption" color="text.secondary">
                                {slot.bookedAppointments} booked
                              </Typography>
                            )}
                          </Box>

                          {slot.notes && (
                            <Box>
                              <Typography variant="caption" color="text.secondary">
                                Notes:
                              </Typography>
                              <Typography variant="body2">{slot.notes}</Typography>
                            </Box>
                          )}
                        </Stack>
                      </CardContent>
                      <CardActions sx={{ justifyContent: 'flex-end', px: 2, pb: 2 }}>
                        <Tooltip title="Edit">
                          <IconButton
                            size="small"
                            color="primary"
                            onClick={() => handleEdit(slot)}
                          >
                            <EditIcon />
                          </IconButton>
                        </Tooltip>
                        <Tooltip title={slot.isActive ? 'Deactivate' : 'Activate'}>
                          <IconButton
                            size="small"
                            color={slot.isActive ? 'warning' : 'success'}
                            onClick={() => handleToggleActive(slot.id)}
                          >
                            <ToggleIcon />
                          </IconButton>
                        </Tooltip>
                        <Tooltip title="Delete">
                          <IconButton
                            size="small"
                            color="error"
                            onClick={() => handleDeleteClick(slot)}
                          >
                            <DeleteIcon />
                          </IconButton>
                        </Tooltip>
                      </CardActions>
                    </Card>
                  </Grid>
                ))}
              </Grid>
            </Paper>
          ))}
        </Stack>
      )}

      <CreateTimeSlotDialog
        open={openCreateDialog}
        onClose={() => setOpenCreateDialog(false)}
        doctorId={selectedDoctor}
        doctors={doctors}
        onSuccess={() => {
          setOpenCreateDialog(false);
          fetchTimeSlots();
          setSuccess('Time slot created successfully');
          setTimeout(() => setSuccess(null), 3000);
        }}
      />

      <EditTimeSlotDialog
        open={openEditDialog}
        onClose={() => {
          setOpenEditDialog(false);
          setEditingSlot(null);
        }}
        timeSlot={editingSlot}
        onSuccess={() => {
          setOpenEditDialog(false);
          setEditingSlot(null);
          fetchTimeSlots();
          setSuccess('Time slot updated successfully');
          setTimeout(() => setSuccess(null), 3000);
        }}
      />

      <BulkCreateDialog
        open={openBulkDialog}
        onClose={() => setOpenBulkDialog(false)}
        doctorId={selectedDoctor}
        doctors={doctors}
        onSuccess={(count) => {
          setOpenBulkDialog(false);
          fetchTimeSlots();
          setSuccess(`Successfully created ${count} time slots`);
          setTimeout(() => setSuccess(null), 3000);
        }}
      />

      <Dialog open={openDeleteDialog} onClose={() => setOpenDeleteDialog(false)}>
        <DialogTitle>Confirm Delete</DialogTitle>
        <DialogContent>
          <Typography>
            Are you sure you want to delete this time slot?
          </Typography>
          {deletingSlot && (
            <Box sx={{ mt: 2, p: 2, bgcolor: 'grey.100', borderRadius: 1 }}>
              <Typography variant="body2" color="text.secondary">
                Date: {formatDate(deletingSlot.date)}
              </Typography>
              <Typography variant="body2" color="text.secondary">
                Time: {formatTime(deletingSlot.startTime)} - {formatTime(deletingSlot.endTime)}
              </Typography>
              {deletingSlot.bookedAppointments > 0 && (
                <Alert severity="warning" sx={{ mt: 1 }}>
                  This slot has {deletingSlot.bookedAppointments} booked appointment(s)!
                </Alert>
              )}
            </Box>
          )}
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setOpenDeleteDialog(false)}>Cancel</Button>
          <Button onClick={handleDeleteConfirm} color="error" variant="contained">
            Delete
          </Button>
        </DialogActions>
      </Dialog>
    </Container>
  );
};

interface CreateDialogProps {
  open: boolean;
  onClose: () => void;
  doctorId: string;
  doctors: Doctor[];
  onSuccess: () => void;
}

const CreateTimeSlotDialog: React.FC<CreateDialogProps> = ({
  open,
  onClose,
  doctorId,
  doctors,
  onSuccess,
}) => {
  const [formData, setFormData] = useState({
    doctorId: doctorId,
    date: new Date().toISOString().split('T')[0],
    startTime: '09:00',
    endTime: '17:00',
    slotDuration: 30,
    notes: '',
  });
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    setFormData((prev) => ({ ...prev, doctorId }));
  }, [doctorId]);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setError(null);

    try {
      await timeSlotService.create(formData);
      onSuccess();
    } catch (err: any) {
      setError(err.response?.data?.message || 'Failed to create time slot');
    } finally {
      setLoading(false);
    }
  };

  return (
    <Dialog open={open} onClose={onClose} maxWidth="sm" fullWidth>
      <DialogTitle>Create Time Slot</DialogTitle>
      <form onSubmit={handleSubmit}>
        <DialogContent>
          <Stack spacing={3}>
            {error && <Alert severity="error">{error}</Alert>}

            <FormControl fullWidth>
              <InputLabel>Doctor</InputLabel>
              <Select
                value={formData.doctorId}
                label="Doctor"
                onChange={(e) => setFormData({ ...formData, doctorId: e.target.value })}
                required
              >
                {doctors.map((doctor) => (
                  <MenuItem key={doctor.id} value={doctor.id}>
                    Dr. {doctor.firstName} {doctor.lastName}
                  </MenuItem>
                ))}
              </Select>
            </FormControl>

            <TextField
              fullWidth
              label="Date"
              type="date"
              value={formData.date}
              onChange={(e) => setFormData({ ...formData, date: e.target.value })}
              InputLabelProps={{ shrink: true }}
              inputProps={{ min: new Date().toISOString().split('T')[0] }}
              required
            />

            <Grid container spacing={2}>
              <Grid item xs={6}>
                <TextField
                  fullWidth
                  label="Start Time"
                  type="time"
                  value={formData.startTime}
                  onChange={(e) => setFormData({ ...formData, startTime: e.target.value })}
                  InputLabelProps={{ shrink: true }}
                  required
                />
              </Grid>
              <Grid item xs={6}>
                <TextField
                  fullWidth
                  label="End Time"
                  type="time"
                  value={formData.endTime}
                  onChange={(e) => setFormData({ ...formData, endTime: e.target.value })}
                  InputLabelProps={{ shrink: true }}
                  required
                />
              </Grid>
            </Grid>

            <FormControl fullWidth>
              <InputLabel>Slot Duration</InputLabel>
              <Select
                value={formData.slotDuration}
                label="Slot Duration"
                onChange={(e) => setFormData({ ...formData, slotDuration: Number(e.target.value) })}
                required
              >
                <MenuItem value={15}>15 minutes</MenuItem>
                <MenuItem value={30}>30 minutes</MenuItem>
                <MenuItem value={45}>45 minutes</MenuItem>
                <MenuItem value={60}>60 minutes</MenuItem>
              </Select>
            </FormControl>

            <TextField
              fullWidth
              label="Notes (Optional)"
              multiline
              rows={2}
              value={formData.notes}
              onChange={(e) => setFormData({ ...formData, notes: e.target.value })}
              placeholder="e.g., Morning shift, Special hours"
            />
          </Stack>
        </DialogContent>
        <DialogActions sx={{ px: 3, pb: 3 }}>
          <Button onClick={onClose} disabled={loading}>
            Cancel
          </Button>
          <Button type="submit" variant="contained" disabled={loading}>
            {loading ? <CircularProgress size={24} /> : 'Create Time Slot'}
          </Button>
        </DialogActions>
      </form>
    </Dialog>
  );
};

interface EditDialogProps {
  open: boolean;
  onClose: () => void;
  timeSlot: TimeSlot | null;
  onSuccess: () => void;
}

const EditTimeSlotDialog: React.FC<EditDialogProps> = ({
  open,
  onClose,
  timeSlot,
  onSuccess,
}) => {
  const [formData, setFormData] = useState({
    startTime: '',
    endTime: '',
    slotDuration: 30,
    isActive: true,
    notes: '',
  });
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (timeSlot) {
      setFormData({
        startTime: timeSlot.startTime,
        endTime: timeSlot.endTime,
        slotDuration: timeSlot.slotDuration,
        isActive: timeSlot.isActive,
        notes: timeSlot.notes || '',
      });
    }
  }, [timeSlot]);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!timeSlot) return;

    setLoading(true);
    setError(null);

    try {
      await timeSlotService.update(timeSlot.id, formData);
      onSuccess();
    } catch (err: any) {
      setError(err.response?.data?.message || 'Failed to update time slot');
    } finally {
      setLoading(false);
    }
  };

  if (!timeSlot) return null;

  return (
    <Dialog open={open} onClose={onClose} maxWidth="sm" fullWidth>
      <DialogTitle>Edit Time Slot</DialogTitle>
      <form onSubmit={handleSubmit}>
        <DialogContent>
          {error && (
            <Alert severity="error" sx={{ mb: 2 }}>
              {error}
            </Alert>
          )}
          <Stack spacing={3}>
            <Box>
              <Typography variant="subtitle2" color="text.secondary" gutterBottom>
                Date
              </Typography>
              <Typography variant="body1">
                {new Date(timeSlot.date).toLocaleDateString('en-US', {
                  weekday: 'long',
                  year: 'numeric',
                  month: 'long',
                  day: 'numeric',
                })}
              </Typography>
            </Box>

            <Grid container spacing={2}>
              <Grid item xs={6}>
                <TextField
                  fullWidth
                  label="Start Time"
                  type="time"
                  value={formData.startTime}
                  onChange={(e) => setFormData({ ...formData, startTime: e.target.value })}
                  InputLabelProps={{ shrink: true }}
                  required
                />
              </Grid>
              <Grid item xs={6}>
                <TextField
                  fullWidth
                  label="End Time"
                  type="time"
                  value={formData.endTime}
                  onChange={(e) => setFormData({ ...formData, endTime: e.target.value })}
                  InputLabelProps={{ shrink: true }}
                  required
                />
              </Grid>
            </Grid>

            <FormControl fullWidth>
              <InputLabel>Slot Duration</InputLabel>
              <Select
                value={formData.slotDuration}
                label="Slot Duration"
                onChange={(e) => setFormData({ ...formData, slotDuration: Number(e.target.value) })}
                required
              >
                <MenuItem value={15}>15 minutes</MenuItem>
                <MenuItem value={30}>30 minutes</MenuItem>
                <MenuItem value={45}>45 minutes</MenuItem>
                <MenuItem value={60}>60 minutes</MenuItem>
              </Select>
            </FormControl>

            <FormControl fullWidth>
              <InputLabel>Status</InputLabel>
              <Select
                value={formData.isActive ? 'active' : 'inactive'}
                label="Status"
                onChange={(e) => setFormData({ ...formData, isActive: e.target.value === 'active' })}
              >
                <MenuItem value="active">Active</MenuItem>
                <MenuItem value="inactive">Inactive</MenuItem>
              </Select>
            </FormControl>

            <TextField
              fullWidth
              label="Notes (Optional)"
              multiline
              rows={2}
              value={formData.notes}
              onChange={(e) => setFormData({ ...formData, notes: e.target.value })}
              placeholder="e.g., Morning shift, Special hours"
            />

            {timeSlot.bookedAppointments > 0 && (
              <Alert severity="warning">
                This time slot has {timeSlot.bookedAppointments} booked appointment(s). 
                Changes may affect existing bookings.
              </Alert>
            )}
          </Stack>
        </DialogContent>
        <DialogActions sx={{ px: 3, pb: 3 }}>
          <Button onClick={onClose} disabled={loading}>
            Cancel
          </Button>
          <Button type="submit" variant="contained" disabled={loading}>
            {loading ? <CircularProgress size={24} /> : 'Update Time Slot'}
          </Button>
        </DialogActions>
      </form>
    </Dialog>
  );
};

interface BulkDialogProps {
  open: boolean;
  onClose: () => void;
  doctorId: string;
  doctors: Doctor[];
  onSuccess: (count: number) => void;
}

const BulkCreateDialog: React.FC<BulkDialogProps> = ({
  open,
  onClose,
  doctorId,
  doctors,
  onSuccess,
}) => {
  const [formData, setFormData] = useState({
    doctorId: doctorId,
    startDate: new Date().toISOString().split('T')[0],
    endDate: new Date(Date.now() + 30 * 24 * 60 * 60 * 1000).toISOString().split('T')[0],
    startTime: '09:00',
    endTime: '17:00',
    slotDuration: 30,
    daysOfWeek: [1, 2, 3, 4, 5],
    notes: '',
  });
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    setFormData((prev) => ({ ...prev, doctorId }));
  }, [doctorId]);

  const daysOfWeek = [
    { value: 0, label: 'Sun' },
    { value: 1, label: 'Mon' },
    { value: 2, label: 'Tue' },
    { value: 3, label: 'Wed' },
    { value: 4, label: 'Thu' },
    { value: 5, label: 'Fri' },
    { value: 6, label: 'Sat' },
  ];

  const toggleDay = (day: number) => {
    if (formData.daysOfWeek.includes(day)) {
      setFormData({
        ...formData,
        daysOfWeek: formData.daysOfWeek.filter((d) => d !== day),
      });
    } else {
      setFormData({
        ...formData,
        daysOfWeek: [...formData.daysOfWeek, day].sort(),
      });
    }
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();

    if (formData.daysOfWeek.length === 0) {
      setError('Please select at least one day of the week');
      return;
    }

    setLoading(true);
    setError(null);

    try {
      const result = await timeSlotService.createBulk(formData);
      onSuccess(result.timeSlots.length);
    } catch (err: any) {
      setError(err.response?.data?.message || 'Failed to create time slots');
    } finally {
      setLoading(false);
    }
  };

  return (
    <Dialog open={open} onClose={onClose} maxWidth="md" fullWidth>
      <DialogTitle>Bulk Create Time Slots</DialogTitle>
      <form onSubmit={handleSubmit}>
        <DialogContent>
          <Stack spacing={3}>
            {error && <Alert severity="error">{error}</Alert>}

            <Alert severity="info">
              Create multiple time slots across selected dates and days of the week
            </Alert>

            <FormControl fullWidth>
              <InputLabel>Doctor</InputLabel>
              <Select
                value={formData.doctorId}
                label="Doctor"
                onChange={(e) => setFormData({ ...formData, doctorId: e.target.value })}
                required
              >
                {doctors.map((doctor) => (
                  <MenuItem key={doctor.id} value={doctor.id}>
                    Dr. {doctor.firstName} {doctor.lastName}
                  </MenuItem>
                ))}
              </Select>
            </FormControl>

            <Grid container spacing={2}>
              <Grid item xs={6}>
                <TextField
                  fullWidth
                  label="Start Date"
                  type="date"
                  value={formData.startDate}
                  onChange={(e) => setFormData({ ...formData, startDate: e.target.value })}
                  InputLabelProps={{ shrink: true }}
                  inputProps={{ min: new Date().toISOString().split('T')[0] }}
                  required
                />
              </Grid>
              <Grid item xs={6}>
                <TextField
                  fullWidth
                  label="End Date"
                  type="date"
                  value={formData.endDate}
                  onChange={(e) => setFormData({ ...formData, endDate: e.target.value })}
                  InputLabelProps={{ shrink: true }}
                  inputProps={{ min: formData.startDate }}
                  required
                />
              </Grid>
            </Grid>

            <Grid container spacing={2}>
              <Grid item xs={6}>
                <TextField
                  fullWidth
                  label="Start Time"
                  type="time"
                  value={formData.startTime}
                  onChange={(e) => setFormData({ ...formData, startTime: e.target.value })}
                  InputLabelProps={{ shrink: true }}
                  required
                />
              </Grid>
              <Grid item xs={6}>
                <TextField
                  fullWidth
                  label="End Time"
                  type="time"
                  value={formData.endTime}
                  onChange={(e) => setFormData({ ...formData, endTime: e.target.value })}
                  InputLabelProps={{ shrink: true }}
                  required
                />
              </Grid>
            </Grid>

            <FormControl fullWidth>
              <InputLabel>Slot Duration</InputLabel>
              <Select
                value={formData.slotDuration}
                label="Slot Duration"
                onChange={(e) => setFormData({ ...formData, slotDuration: Number(e.target.value) })}
                required
              >
                <MenuItem value={15}>15 minutes</MenuItem>
                <MenuItem value={30}>30 minutes</MenuItem>
                <MenuItem value={45}>45 minutes</MenuItem>
                <MenuItem value={60}>60 minutes</MenuItem>
              </Select>
            </FormControl>

            <Box>
              <Typography variant="subtitle2" gutterBottom>
                Days of Week
              </Typography>
              <Box sx={{ display: 'flex', gap: 1, flexWrap: 'wrap' }}>
                {daysOfWeek.map((day) => (
                  <Chip
                    key={day.value}
                    label={day.label}
                    onClick={() => toggleDay(day.value)}
                    color={formData.daysOfWeek.includes(day.value) ? 'primary' : 'default'}
                    variant={formData.daysOfWeek.includes(day.value) ? 'filled' : 'outlined'}
                  />
                ))}
              </Box>
            </Box>

            <TextField
              fullWidth
              label="Notes (Optional)"
              multiline
              rows={2}
              value={formData.notes}
              onChange={(e) => setFormData({ ...formData, notes: e.target.value })}
              placeholder="e.g., Regular working hours"
            />
          </Stack>
        </DialogContent>
        <DialogActions sx={{ px: 3, pb: 3 }}>
          <Button onClick={onClose} disabled={loading}>
            Cancel
          </Button>
          <Button type="submit" variant="contained" disabled={loading}>
            {loading ? <CircularProgress size={24} /> : 'Create Time Slots'}
          </Button>
        </DialogActions>
      </form>
    </Dialog>
  );
};

export default TimeSlotsPage;
