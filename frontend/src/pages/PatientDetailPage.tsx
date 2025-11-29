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
import { Edit, ArrowBack } from '@mui/icons-material';
import { useNavigate, useParams } from 'react-router-dom';
import type { Patient } from '../types/index';
import { patientService } from '../services/patientService';

const PatientDetailPage: React.FC = () => {
  const navigate = useNavigate();
  const { id } = useParams<{ id: string }>();
  const [patient, setPatient] = useState<Patient | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    if (id) {
      loadPatient(id);
    }
  }, [id]);

  const loadPatient = async (patientId: string) => {
    try {
      setLoading(true);
      const data = await patientService.getById(patientId);
      setPatient(data);
      setError('');
    } catch (err: any) {
      setError(err.response?.data?.message || 'Failed to load patient details');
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

  const calculateAge = (dateOfBirth: string) => {
    const today = new Date();
    const birthDate = new Date(dateOfBirth);
    let age = today.getFullYear() - birthDate.getFullYear();
    const monthDiff = today.getMonth() - birthDate.getMonth();
    if (monthDiff < 0 || (monthDiff === 0 && today.getDate() < birthDate.getDate())) {
      age--;
    }
    return age;
  };

  if (loading) {
    return (
      <Box sx={{ display: 'flex', justifyContent: 'center', alignItems: 'center', minHeight: '400px' }}>
        <CircularProgress />
      </Box>
    );
  }

  if (error || !patient) {
    return (
      <Container maxWidth="lg">
        <Alert severity="error">{error || 'Patient not found'}</Alert>
        <Button startIcon={<ArrowBack />} onClick={() => navigate('/patients')} sx={{ mt: 2 }}>
          Back to Patients
        </Button>
      </Container>
    );
  }

  return (
    <Container maxWidth="lg">
      <Box sx={{ mb: 4, display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
        <Typography variant="h4">Patient Details</Typography>
        <Box sx={{ display: 'flex', gap: 2 }}>
          <Button
            variant="outlined"
            startIcon={<ArrowBack />}
            onClick={() => navigate('/patients')}
          >
            Back
          </Button>
          <Button
            variant="contained"
            startIcon={<Edit />}
            onClick={() => navigate(`/patients/${patient.id}/edit`)}
          >
            Edit Patient
          </Button>
        </Box>
      </Box>

      <Paper sx={{ p: 3, mb: 3 }}>
        <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', mb: 3 }}>
          <Typography variant="h5">
            {patient.firstName} {patient.lastName}
          </Typography>
          <Chip
            label={patient.isActive ? 'Active' : 'Inactive'}
            color={patient.isActive ? 'success' : 'default'}
          />
        </Box>

        <Divider sx={{ mb: 3 }} />

        <Grid container spacing={3}>
          <Grid item xs={12} md={6}>
            <Typography variant="subtitle2" color="text.secondary" gutterBottom>
              National ID
            </Typography>
            <Typography variant="body1" sx={{ mb: 2 }}>
              {patient.nationalId}
            </Typography>

            <Typography variant="subtitle2" color="text.secondary" gutterBottom>
              Phone Number
            </Typography>
            <Typography variant="body1" sx={{ mb: 2 }}>
              {patient.phoneNumber}
            </Typography>

            <Typography variant="subtitle2" color="text.secondary" gutterBottom>
              Email
            </Typography>
            <Typography variant="body1" sx={{ mb: 2 }}>
              {patient.email || 'Not provided'}
            </Typography>

            <Typography variant="subtitle2" color="text.secondary" gutterBottom>
              Address
            </Typography>
            <Typography variant="body1" sx={{ mb: 2 }}>
              {patient.address || 'Not provided'}
            </Typography>
          </Grid>

          <Grid item xs={12} md={6}>
            <Typography variant="subtitle2" color="text.secondary" gutterBottom>
              Date of Birth
            </Typography>
            <Typography variant="body1" sx={{ mb: 2 }}>
              {formatDate(patient.dateOfBirth)} ({calculateAge(patient.dateOfBirth)} years old)
            </Typography>

            <Typography variant="subtitle2" color="text.secondary" gutterBottom>
              Gender
            </Typography>
            <Typography variant="body1" sx={{ mb: 2 }}>
              {patient.gender}
            </Typography>

            <Typography variant="subtitle2" color="text.secondary" gutterBottom>
              Blood Type
            </Typography>
            <Typography variant="body1" sx={{ mb: 2 }}>
              {patient.bloodType || 'Not provided'}
            </Typography>

            <Typography variant="subtitle2" color="text.secondary" gutterBottom>
              Registration Date
            </Typography>
            <Typography variant="body1" sx={{ mb: 2 }}>
              {formatDate(patient.createdAt)}
            </Typography>
          </Grid>
        </Grid>
      </Paper>

      <Paper sx={{ p: 3 }}>
        <Typography variant="h6" gutterBottom>
          Medical Information
        </Typography>
        <Divider sx={{ mb: 3 }} />

        <Grid container spacing={3}>
          <Grid item xs={12}>
            <Typography variant="subtitle2" color="text.secondary" gutterBottom>
              Allergies
            </Typography>
            <Typography variant="body1" sx={{ mb: 2 }}>
              {patient.allergies || 'None reported'}
            </Typography>

            <Typography variant="subtitle2" color="text.secondary" gutterBottom>
              Chronic Conditions
            </Typography>
            <Typography variant="body1">
              {patient.chronicConditions || 'None reported'}
            </Typography>
          </Grid>
        </Grid>
      </Paper>
    </Container>
  );
};

export default PatientDetailPage;
