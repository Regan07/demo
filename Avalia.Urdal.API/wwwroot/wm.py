#!/usr/bin/env python3
"""
PDF Watermark Script
Adds text watermarks to PDF files
"""

from PyPDF2 import PdfReader, PdfWriter
from reportlab.pdfgen import canvas
from reportlab.lib.pagesizes import letter
from reportlab.lib.colors import Color
import argparse
import sys
import io

def create_watermark(text, page_width, page_height, position='center', 
                     opacity=0.3, font_size=60, color='gray', rotation=45):
    """Create a watermark PDF in memory"""
    # Create a buffer to hold PDF data
    buffer = io.BytesIO()
    
    # Create canvas
    c = canvas.Canvas(buffer, pagesize=(page_width, page_height))
    
    # Set font
    c.setFont("Helvetica-Bold", font_size)
    
    # Parse color
    if color.startswith('#'):
        color = color.lstrip('#')

    # Try to parse as 6-digit hex
    if len(color) == 6: 
        try:
             r = int(color[0:2], 16) / 255.0
             g = int(color[2:4], 16) / 255.0
             b = int(color[4:6], 16) / 255.0
             rgb = Color(r, g, b, alpha=opacity)
        except:
             # Not a valid hex, fall back to default (gray)
             rgb = Color(0.5, 0.5, 0.5, alpha=opacity)
    else:
        # Default to gray if not 6 chars
        rgb = Color(0.5, 0.5, 0.5, alpha=opacity)
    
    c.setFillColor(rgb)
    
    # Calculate text position
    text_width = c.stringWidth(text, "Helvetica-Bold", font_size)
    
    if position == 'center':
        x = (page_width - text_width) / 2
        y = page_height / 2
    elif position == 'top-center':
        x = (page_width - text_width) / 2
        y = page_height - 100
    elif position == 'bottom-center':
        x = (page_width - text_width) / 2
        y = 50
    elif position == 'diagonal':
        x = page_width / 2
        y = page_height / 2
        c.saveState()
        c.translate(x, y)
        c.rotate(rotation)
        c.drawCentredString(0, 0, text)
        c.restoreState()
        c.showPage()
        c.save()
        buffer.seek(0)
        return buffer
    else:
        x = (page_width - text_width) / 2
        y = page_height / 2
    
    # Draw text
    c.drawString(x, y, text)
    c.showPage()
    c.save()
    
    buffer.seek(0)
    return buffer

def add_watermark_to_pdf(input_path, output_path, text, position='diagonal',
                         opacity=0.3, font_size=60, color='gray', rotation=45):
    """Add watermark to all pages of a PDF"""
    try:
        # Read input PDF into memory to allow safe overwriting of the input file
        with open(input_path, 'rb') as f:
            input_data = io.BytesIO(f.read())
            
        pdf_reader = PdfReader(input_data)
    except FileNotFoundError:
        print(f"Error: Input file '{input_path}' not found!")
        return False
    except Exception as e:
        print(f"Error reading PDF: {e}")
        return False
    
    # Create PDF writer
    pdf_writer = PdfWriter()
    
    # Process each page
    for page_num, page in enumerate(pdf_reader.pages):
        # Get page dimensions
        page_width = float(page.mediabox.width)
        page_height = float(page.mediabox.height)
        
        # Create watermark for this page size
        watermark_buffer = create_watermark(text, page_width, page_height, 
                                           position, opacity, font_size, color, rotation)
        
        # Read watermark PDF
        watermark_reader = PdfReader(watermark_buffer)
        watermark_page = watermark_reader.pages[0]
        
        # Merge watermark with page
        page.merge_page(watermark_page)
        
        # Add to writer
        pdf_writer.add_page(page)
        
        print(f"Processed page {page_num + 1}/{len(pdf_reader.pages)}")
    
    # Save output PDF
    try:
        with open(output_path, 'wb') as output_file:
            pdf_writer.write(output_file)
        print(f"\nWatermarked PDF saved to: {output_path}")
        return True
    except Exception as e:
        print(f"Error saving PDF: {e}")
        return False

def main():
    parser = argparse.ArgumentParser(description='Add watermark to PDF files')
    parser.add_argument('input', help='Input PDF file')
    parser.add_argument('text', help='Watermark text')
    parser.add_argument('-o', '--output', help='Output PDF file (default: input_watermarked.pdf)')
    parser.add_argument('-p', '--position', default='diagonal',
                       choices=['center', 'top-center', 'bottom-center', 'diagonal'],
                       help='Watermark position (default: diagonal)')
    parser.add_argument('-a', '--opacity', type=float, default=0.2,
                       help='Watermark opacity 0.0-1.0 (default: 0.2)')
    parser.add_argument('-s', '--size', type=int, default=60,
                       help='Font size (default: 60)')
    parser.add_argument('-c', '--color', default='#000000',
                       help='Text color (default: hex code like #000000)')
    parser.add_argument('-r', '--rotation', type=int, default=45,
                       help='Rotation angle for diagonal watermark (default: 45)')
    
    args = parser.parse_args()
    
    # Generate output filename if not provided
    if not args.output:
        if args.input.lower().endswith('.pdf'):
            args.output = args.input[:-4] + '_watermarked.pdf'
        else:
            args.output = args.input + '_watermarked.pdf'
    
    # Add watermark
    success = add_watermark_to_pdf(args.input, args.output, args.text,
                                   args.position, args.opacity, args.size, 
                                   args.color, args.rotation)
    
    if not success:
        sys.exit(1)

if __name__ == '__main__':
    main()