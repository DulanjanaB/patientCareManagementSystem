import React from 'react';
import { Box, Typography, Button } from '@mui/material';
import { 
  PersonAdd, 
  EventAvailable, 
  SearchOff,
  FolderOpen,
  InboxOutlined,
} from '@mui/icons-material';

interface EmptyStateProps {
  variant?: 'patients' | 'appointments' | 'search' | 'general' | 'inbox';
  title?: string;
  description?: string;
  actionLabel?: string;
  onAction?: () => void;
}

export const EmptyState: React.FC<EmptyStateProps> = ({ 
  variant = 'general',
  title,
  description,
  actionLabel,
  onAction,
}) => {
  const getIcon = () => {
    switch (variant) {
      case 'patients':
        return <PersonAdd sx={{ fontSize: 80, color: 'text.disabled' }} />;
      case 'appointments':
        return <EventAvailable sx={{ fontSize: 80, color: 'text.disabled' }} />;
      case 'search':
        return <SearchOff sx={{ fontSize: 80, color: 'text.disabled' }} />;
      case 'inbox':
        return <InboxOutlined sx={{ fontSize: 80, color: 'text.disabled' }} />;
      default:
        return <FolderOpen sx={{ fontSize: 80, color: 'text.disabled' }} />;
    }
  };

  const getDefaultTitle = () => {
    switch (variant) {
      case 'patients':
        return 'No patients found';
      case 'appointments':
        return 'No appointments found';
      case 'search':
        return 'No results found';
      case 'inbox':
        return 'Nothing here yet';
      default:
        return 'No data available';
    }
  };

  const getDefaultDescription = () => {
    switch (variant) {
      case 'patients':
        return 'Start by adding your first patient';
      case 'appointments':
        return 'Book your first appointment to get started';
      case 'search':
        return 'Try adjusting your search criteria';
      case 'inbox':
        return 'Check back later for updates';
      default:
        return 'There is no data to display at the moment';
    }
  };

  const getDefaultActionLabel = () => {
    switch (variant) {
      case 'patients':
        return 'Add Patient';
      case 'appointments':
        return 'Book Appointment';
      default:
        return 'Get Started';
    }
  };

  return (
    <Box
      sx={{
        display: 'flex',
        flexDirection: 'column',
        alignItems: 'center',
        justifyContent: 'center',
        py: 8,
        px: 3,
        textAlign: 'center',
      }}
    >
      <Box sx={{ mb: 3 }}>
        {getIcon()}
      </Box>
      <Typography 
        variant="h5" 
        sx={{ 
          fontWeight: 600, 
          color: 'text.secondary',
          mb: 1,
        }}
      >
        {title || getDefaultTitle()}
      </Typography>
      <Typography 
        variant="body1" 
        color="text.secondary"
        sx={{ mb: 3, maxWidth: 400 }}
      >
        {description || getDefaultDescription()}
      </Typography>
      {onAction && (
        <Button
          variant="contained"
          onClick={onAction}
          sx={{
            mt: 1,
            borderRadius: 2,
            px: 4,
            py: 1.5,
            background: 'linear-gradient(135deg, #667eea 0%, #764ba2 100%)',
            boxShadow: '0 4px 15px rgba(102, 126, 234, 0.4)',
            '&:hover': {
              boxShadow: '0 6px 20px rgba(102, 126, 234, 0.5)',
              transform: 'translateY(-2px)',
            },
          }}
        >
          {actionLabel || getDefaultActionLabel()}
        </Button>
      )}
    </Box>
  );
};

export default EmptyState;
