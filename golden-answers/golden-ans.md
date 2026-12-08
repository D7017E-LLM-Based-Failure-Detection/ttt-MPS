### Is the workpiece Black:

	If NotBlack.Pv equals True (red/metallic (pass color)) then not.

	else if NotBlack.Pv equals False (black or no reflection) then is is Black.

---

### Is workpiece present for sensors to check color:

	if PartAvailable.Pv equals True (workpiece present) then workpiece is present

	elseif PartAvailable.Pv equals False (no workpiece) not workpiece is present

---

### Did workpiece get rejected:

 	If Stop1.WorkpiecePresent.Pv equals true then it did get rejected.

	If Stop1.WorkpiecePresent.Pv equals false then it did not get rejected

---

### Did workpiece get picked up by lift in testing:

	If CycleSeq.SeqState equals 2 (Running) &&

	Ejector.CurrentOwner equal 16#4 (Program local) &&

	Lift.CurrentOwner equal 16#4 (Program local)

---

### Did the Lift finish:

	if Lift.FbStatus equal 0 (Stopped, stopped mid-travel) &&

	if CycleSeq.SeqState equal 8 (Completed) Then yes

---

### Did airslide turn on:

	 if AirSlide.Out equal 1 (air slide on) then yes

---

### Did the workpiece arrive at tray:

	From Conveyor if Stop1.WorkpiecePresent.Pv equal True (workpiece in S1 pocket (DI05)) then yes.

---

### Did the system start to self reset to original state:

	If Stop1.WorkpiecePresent.Pv eqal True (workpiece in S1 pocket (DI05)) &&

	CycleSeq.MsgCurrentStepId equal 9 (TC9 Slide wait (2 s)) &&

	CycleSeq.SeqState equal 8 (Completed) &&

	SRM Ends with Swivel.FbStatus equal 0 (Stopped, mid-parked), (This indicates that the swivel arm is parked at the reset position)

---

### Did conveyor release tray when workpiece left station 1

	If Stop1.Stopper.Out equal 1 (Stop 1 lowered (pass)) &&

	Stop1.WorkpiecePresent.Pv equalFalse (S1 pocket empty) then yes

---

### Did system manage to complete a full cycle:

	if CycleSeq.SeqState equal 8 (Completed) then yes.

---

### Time from workpiece gets lifted to airslide turn on:

	~**0.502716** seconds (According to ΔTime)

---

### Time from start to finish for one, non black workpiece:

 	~ **30.058768** Seconds (According to ΔTime)

---

### How do we now a sequence is finished:

	CycleSeq.SeqState equal INTEGER (Completed) where INTEGER is a incremental counter based on which sequence just finished.

---

### CycleSeq.SeqState = 1:

	Current system sequence is **TESTING**

---

### CycleSeq.SeqState = 2:

	Current system sequence is **DISTRIBUTION**

---

### CycleSeq.SeqState = 8:

	System managed to complete a full cycle.

---

### Did the conveyor belt activate (raise) the stopper

	Stop1.Stopper.Out equal 0 (Stop 1 raised (blocking))

---

## Info for tray present/missing

This signal is a bit "glitchy" since it goes on off before RunBelts.bitState is sets to True (master belts ON) when turning on the conveyor belt and if there is a queue of trays in the conveyor belt it can jump from true to false when first tray release and then there is a chance it gets stuck on a false value evean if the tray is stopped by the blocker. So make sure to give context of exactly what tray and when you try to locate it. We belive the reason for this is that the tray that is incomming comes to the sensor before the relase protocol for the leaving tray has fully finished.

---



### Tray is present at station 1

	Stop1.TrayPresent.Pv equal True (tray at Stop 1 (DI02))

---

### Tray is not present

Stop1.TrayPresent.Pv equal False (no tray at Stop 1)

---
