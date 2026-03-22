<template>
  <div>
    <h2>Upcoming Events</h2>
    <div v-if="loading">Loading events...</div>
    <div v-else>
      <div v-for="event in events" :key="event.id" class="event-card">
        <h3>{{ event.name }}</h3>
        <p><strong>Dates:</strong> {{ formatDate(event.startDate) }} - {{ formatDate(event.endDate) }}</p>
        <p><strong>Spots Left:</strong> {{ event.spotsLeft }}</p>
        <div v-if="event.isPast">
          <span class="error">Event has ended.</span>
        </div>
        <div v-else-if="event.spotsLeft === 0">
          <span class="error">Event is full.</span>
        </div>
        <div v-else>
          <RegistrationForm :eventId="event.id" @registered="fetchEvents" />
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import axios from 'axios';
import RegistrationForm from './RegistrationForm.vue';

export default {
  name: 'EventList',
  components: { RegistrationForm },
  data() {
    return {
      events: [],
      loading: true
    };
  },
  methods: {
    async fetchEvents() {
      this.loading = true;
      try {
        const res = await axios.get('http://localhost:5000/api/events');
        this.events = res.data;
      } catch (e) {
        this.events = [];
      }
      this.loading = false;
    },
    formatDate(dateStr) {
      const d = new Date(dateStr);
      return d.toLocaleDateString();
    }
  },
  mounted() {
    this.fetchEvents();
  }
};
</script>

<style scoped>
.event-card {
  border: 1px solid #ddd;
  border-radius: 6px;
  padding: 18px;
  margin-bottom: 24px;
  background: #fafafa;
}
.error {
  color: #c00;
  font-weight: bold;
}
</style>
