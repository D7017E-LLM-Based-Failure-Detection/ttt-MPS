/*
 * Created by EcoStruxure Automation Expert.
 */
using System;
using System.ComponentModel;
using System.Collections;
using System.Diagnostics;

using NxtControl.GuiFramework;

namespace HMI.Main.Canvases
{
	/// <summary>
	/// Summary description for V0_HP.
	/// </summary>
	partial class V0_HP
	{
		#region Component Designer generated code
		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			this.HS2 = new Flexbridge.FestoMPS400.Symbols.IOTest16.sDefault();
			this.PS = new Flexbridge.FestoMPS400.Symbols.IOTest16.sDefault();
			// 
			// HS2
			// 
			this.HS2.BeginInit();
			this.HS2.Name = "HS2";
			this.HS2.SecurityToken = ((uint)(4294967295u));
			this.HS2.TagName = "D240100200000001";
			this.HS2.EndInit();
			// 
			// PS
			// 
			this.PS.BeginInit();
			this.PS.DesignMatrix = new NxtControl.Drawing.Matrix2D(1D, 0D, 0D, 1D, 0D, 448D);
			this.PS.Name = "PS";
			this.PS.SecurityToken = ((uint)(4294967295u));
			this.PS.TagName = "D240100200000002";
			this.PS.EndInit();
			// 
			// V0_HP
			// 
			this.Bounds = new NxtControl.Drawing.RectF(((float)(0D)), ((float)(0D)), ((float)(1280D)), ((float)(882D)));
			this.Brush = new NxtControl.Drawing.Brush("CanvasBrush");
			this.Shapes.AddRange(new System.ComponentModel.IComponent[] {
			this.HS2,
			this.PS});
			this.Size = new System.Drawing.Size(1280, 882);
			this.Title = "Handling & Processing";

		}
		private Flexbridge.FestoMPS400.Symbols.IOTest16.sDefault HS2;
		private Flexbridge.FestoMPS400.Symbols.IOTest16.sDefault PS;
		#endregion
	}
}
