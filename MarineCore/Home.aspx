<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Home.aspx.cs" Inherits="MarineCore.Home" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
    <head runat="server">
        <title>Home</title>
        <link rel="icon" type="image/png" href="/Assets/Images/Logo.png"/>

        <link href="https://fonts.googleapis.com/css2?family=DM+Sans:wght@300;400;500;600;700&family=DM+Mono:wght@400;500&family=Playfair+Display:wght@700&display=swap" rel="stylesheet"/>
        <link href="Assets/CSS/StyleSheet_HomePage.css" rel="stylesheet" type="text/css"  />
        <link href="Assets/CSS/StyleSheet_HomePage_Theme.css" rel="stylesheet" type="text/css" />
    </head>

    <body class="home-page">
        <form id="form1" runat="server">

        <!-- HEADER -->
            <header class="navbar">
                <div class="container nav-content">
                    <div class="logo">
                        <img src="/Assets/Images/Logo.png" alt="MarineCore Logo" class="logo-image" />
                        <div>
                            <h2>Marine Core</h2>
                            <span>MARINE ENGINE SERVICES</span>
                        </div>
                    </div>
                    <nav>
                        <ul>
                            <li><a href="#mission">Mission</a></li>
                            <li><a href="#services">Services</a></li>
                            <li><a href="#why-us">Why Us</a></li>
                            <li><a href="#reviews">Reviews</a></li>
                            <li><a href="#contact">Contact</a></li>
                        </ul>
                    </nav>
                    <a href="Pages\Authentication\Login.aspx" class="login-btn">Login</a>
                </div>
            </header>

        <!-- HERO -->
            <section class="hero">
                <div class="container hero-grid">
                    <div class="hero-content">
                        <div class="hero-label">
                            <span class="line"></span>
                            <p> 1234 Harbor Drive, Marina Bay • +27 21 555 1234</p>
                        </div>
                        <h1>
                        Welcome Aboard
                            <span>Marine Core</span>
                        </h1>
                        <p class="hero-text">
                        South Africa's trusted marine engine specialists.
                        We keep your vessel reliable, your voyages safe,
                        and your engines performing at their absolute best
                        — from harbour to open ocean.
                        </p>
                        <div class="hero-buttons">
                            <a href="#services" class="primary-btn">Explore Our Services</a>
                            <a href="Pages\Authentication\Login.aspx" class="secondary-btn">Portal Login</a> <!-- Will change it later to take the user to the login page-->
                        </div>
                    </div>
                    <div class="hero-features">
                        <div class="feature">✓ OEM-certified parts for all major marine brands</div>
                        <div class="feature">✓ Transparent ZAR invoicing with 15% VAT included</div>
                        <div class="feature">✓ 24/7 emergency response</div>
                        <div class="feature">✓ SAMSA-compliant safety inspections</div>
                        <div class="feature">✓ Digital engine monitoring & service records</div>
                    </div>
                </div>
                <div class="scroll">
                    <span>SCROLL</span>
                    <div class="arrow">⌄</div>
                </div>
            </section>

        <!-- STATS -->
            <section class="stats">
                <div class="container stats-grid">
                    <div class="stat-card">
                        <div class="stat-icon"> <img src="/Assets/Images/Imgs_Used_In_UI_Designs/hourglass.png" alt="hourglass image" /> </div>
                        <h2>15+</h2>
                        <p>Years Experience</p>
                    </div>
                    <div class="stat-card">
                        <div class="stat-icon"><img src="/Assets/Images/Imgs_Used_In_UI_Designs/spanner.png" alt="spanner image"/></div>
                        <h2>500+</h2>
                        <p>Engines Serviced</p>
                    </div>
                    <div class="stat-card">
                        <div class="stat-icon"><img src="/Assets/Images/Imgs_Used_In_UI_Designs/groupPeople.png" alt="image of a group of people"/></div>
                        <h2>200+</h2>
                        <p>Happy Clients</p>
                    </div>
                    <div class="stat-card">
                        <div class="stat-icon"><img src="/Assets/Images/Imgs_Used_In_UI_Designs/call-icon.png" alt="telephone image"/></div>
                        <h2>24/7</h2>
                        <p>Emergency Support</p>
                    </div>
                </div>
            </section>

        <!-- MISSION -->
            <section class="mission" id="mission">
                <div class="container mission-grid">
                    <div class="mission-content">
                        <div class="section-label">
                            <div class="line"></div>
                            <p>OUR MISSION</p>
                        </div>
                        <h2>
                        Keeping South African
                            <span>Vessels at Sea</span>
                        </h2>
                        <p class="mission-description">
                        Seagull Engine was founded on a simple principle:
                        every boat owner deserves expert marine engineering
                        delivered with total transparency.
                        We combine deep technical expertise with honest
                        communication and a genuine love for the sea.
                        </p>
                        <div class="pillar">
                            <div class="pillar-number">I</div>
                            <div>
                                <h4>Technical Excellence</h4>
                                <p>
                                Our technicians train continuously on the latest
                                marine engine technology.
                                We don't guess — we diagnose,
                                document and repair with precision.
                                </p>
                            </div>
                        </div>
                        <div class="pillar">
                            <div class="pillar-number">II</div>
                            <div>
                                <h4>Absolute Transparency</h4>
                                <p>
                                Every quote is itemised.
                                Every invoice is clear.
                                You approve all work before we begin and receive
                                a complete service report afterwards.
                                </p>
                            </div>
                        </div>
                        <div class="pillar">
                            <div class="pillar-number">III</div>
                            <div>
                                <h4>Partnership, Not Transactions</h4>
                                <p>
                                We monitor your engine history,
                                anticipate future maintenance,
                                and help prevent costly failures
                                before they happen.
                                </p>
                            </div>
                        </div>
                    </div>
                    <div class="mission-image">
                        <div class="image-glow"></div>
                        <img src="/Assets/Images/Imgs_Used_In_UI_Designs/bw-330-outrage-sailfish.jpeg" alt="Workshop"/>
                        <div class="workshop-status">
                            <span class="status-dot"></span>
                        WORKSHOP OPERATIONAL
                        </div>
                    </div>
                </div>
            </section>

        <!-- WHY US -->
            <section class="why-us" id="why-us">
                <div class="container">
                    <div class="section-header">
                        <div class="section-label">
                            <div class="line"></div>
                            <p>WHY CHOOSE US</p>
                        </div>
                        <h2>The Seagull Engine Difference</h2>
                        <p class="section-description">
                        Six reasons boat owners across the Western Cape
                        trust us with their most valuable marine investment.
                        </p>
                    </div>
                    <div class="why-grid">
                        <div class="why-card">
                            <h3>Certified Marine Technicians</h3>
                            <p>Every member of our team holds formal marine engine certifications. We train continuously to stay ahead of evolving engine technology.</p>
                        </div>
                        <div class="why-card">
                            <h3>Transparent ZAR Invoicing</h3>
                            <p>Every invoice is itemised in South African Rand with VAT clearly shown before work begins.</p>
                        </div>
                        <div class="why-card">
                            <h3>OEM Parts Guarantee</h3>
                            <p>Genuine manufacturer-approved parts with complete warranty documentation and traceability.</p>
                        </div>
                        <div class="why-card">
                            <h3>Rapid Turnaround</h3>
                            <p>Fast turnaround times without compromising workmanship or safety standards.</p>
                        </div>
                        <div class="why-card">
                            <h3>Owner Direct Communication</h3>
                            <p>Digital records, maintenance history, service reminders and direct communication throughout every repair.</p>
                        </div>
                        <div class="why-card">
                            <h3>24/7 Emergency Support</h3>
                            <p>Marine emergencies never wait. Our emergency response team is available every day of the year.</p>
                        </div>
                    </div>
                </div>
            </section>

        <!-- SERVICES -->
            <section class="services" id="services">
                <div class="container">
                    <div class="services-header">
                        <div class="section-label">
                            <div class="line"></div>
                            <p>OUR SERVICES</p>
                        </div>
                        <div class="services-title">
                            <h2>Everything Your Engine Needs</h2>
                            <p>Six specialised service categories, each delivered by certified technicians using the right tools, genuine parts and proven expertise.</p>
                        </div>
                    </div>
                    <div class="services-grid">
                        <article class="service-card cyan">
                            <div class="service-top"></div>
                            <div class="service-content">
                                <div class="service-header">
                                    <div class="service-icon"><img src="/Assets/Images/Imgs_Used_In_UI_Designs/oilCan.png" alt=""/></div>
                                    <span class="service-tag">Maintenance</span>
                                </div>
                                <h3>Scheduled Maintenance</h3>
                                <p>Comprehensive oil changes, filter replacements, cooling system inspections, fluid checks and complete engine tune-ups to keep your vessel operating at peak performance.</p>
                                <ul>
                                    <li>Oil & Filter Changes</li>
                                    <li>Cooling System Checks</li>
                                    <li>Fuel System Service</li>
                                </ul>
                            </div>
                        </article>
                        <article class="service-card amber">
                            <div class="service-top"></div>
                            <div class="service-content">
                                <div class="service-header">
                                    <div class="service-icon"><img src="/Assets/Images/Imgs_Used_In_UI_Designs/wrench.png" alt=""/></div>
                                    <span class="service-tag">Repair</span>
                                </div>
                                <h3>Engine Repair</h3>
                                <p>Complete diagnostics, troubleshooting, major repairs and full engine overhauls performed by certified marine technicians.</p>
                                <ul>
                                    <li>Diagnosis & Fault Finding</li>
                                    <li>Component Replacement</li>
                                    <li>Sea Trial Testing</li>
                                </ul>
                            </div>
                        </article>
                        <article class="service-card green">
                            <div class="service-top"></div>
                            <div class="service-content">
                                <div class="service-header">
                                    <div class="service-icon"><img src="/Assets/Images/Imgs_Used_In_UI_Designs/shield.png" alt=""/></div>
                                    <span class="service-tag">Parts</span>
                                </div>
                                <h3>Genuine Parts Supply</h3>
                                <p>OEM-certified replacement parts for all major marine engine brands, backed by manufacturer warranty.</p>
                                <ul>
                                    <li>OEM Certified Stock</li>
                                    <li>Major Marine Brands</li>
                                    <li>Warranty Included</li>
                                </ul>
                            </div>
                        </article>
                        <article class="service-card purple">
                            <div class="service-top"></div>
                            <div class="service-content">
                                <div class="service-header">
                                    <div class="service-icon"><img src="/Assets/Images/Imgs_Used_In_UI_Designs/helmet.png" alt=""/></div>
                                    <span class="service-tag">Labor</span>
                                </div>
                                <h3>Professional Labor</h3>
                                <p>Transparent labour rates with certified marine technicians, accurate work logs and no hidden costs.</p>
                                <ul>
                                    <li>Hourly Transparency</li>
                                    <li>Certified Technicians</li>
                                    <li>Detailed Work Logs</li>
                                </ul>
                            </div>
                        </article>
                        <article class="service-card cyan">
                            <div class="service-top"></div>
                            <div class="service-content">
                                <div class="service-header">
                                    <div class="service-icon"><img src="/Assets/Images/Imgs_Used_In_UI_Designs/magnifyingGlass.png" alt=""/></div>
                                    <span class="service-tag">Inspection</span>
                                </div>
                                <h3>Safety Inspection</h3>
                                <p>Annual inspections, insurance surveys, compliance inspections and pre-purchase evaluations.</p>
                                <ul>
                                    <li>SAMSA Compliance</li>
                                    <li>Insurance Reports</li>
                                    <li>Pre-Purchase Surveys</li>
                                </ul>
                            </div>
                        </article>
                        <article class="service-card red">
                            <div class="service-top"></div>
                            <div class="service-content">
                                <div class="service-header">
                                    <div class="service-icon"><img src="/Assets/Images/Imgs_Used_In_UI_Designs/shieldWithBolt.png" alt=""/></div>
                                    <span class="service-tag">Emergency</span>
                                </div>
                                <h3>Emergency Response</h3>
                                <p>Marine engine failures don't wait. Our emergency team is available 24 hours a day for rapid deployment.</p>
                                <ul>
                                    <li>24/7 Response Team</li>
                                    <li>Rapid Deployment</li>
                                    <li>Dockside & At Sea</li>
                                </ul>
                            </div>
                        </article>
                    </div>
                </div>
            </section>

        <!-- CTA -->
            <section class="cta">
                <div class="cta-overlay"></div>
                <div class="container">
                    <div class="cta-content">
                        <span class="cta-badge">GET ENGINE READY</span>
                        <h2>
                        Is Your Engine Ready
                            <span>for the Open Water?</span>
                        </h2>
                        <p>
                        A well-maintained engine is the difference between
                        a confident voyage and a distress call.
                        Don't wait for a breakdown at sea.
                        Let our team prepare your engines before your next departure.
                        </p>
                        <div class="cta-buttons">
                            <a href="Pages\Authentication\Login.aspx" class="btn-secondary">Access Portal</a>
                        </div>
                    </div>
                </div>
            </section>

        <!-- TESTIMONIALS -->
            <section class="testimonials" id="reviews">
                <div class="container">
                    <div class="section-header">
                        <div class="section-label">
                            <div class="line"></div>
                            <p>CLIENT REVIEWS</p>
                        </div>
                        <h2>Trusted By Boat Owners Across South Africa</h2>
                        <p class="section-description">
                        Our reputation has been built through years of honest
                        workmanship, reliable repairs and long-term relationships
                        with our clients.
                        </p>
                    </div>
                    <div class="reviews-grid">
                        <article class="review-card">
                            <div class="stars">★★★★★</div>
                            <p>Seagull Engine completely rebuilt my Volvo Penta. The communication throughout the process was outstanding and the engine now runs like new.</p>
                            <div class="review-footer">
                                <div class="avatar">JM</div>
                                <div>
                                    <h4>James Mitchell</h4>
                                    <span>Cape Town</span>
                                </div>
                            </div>
                        </article>
                        <article class="review-card">
                            <div class="stars">★★★★★</div>
                            <p>Honest pricing, excellent workmanship and no surprises. Everything was explained before work started and completed on schedule.</p>
                            <div class="review-footer">
                                <div class="avatar">SB</div>
                                <div>
                                    <h4>Sarah Brown</h4>
                                    <span>Simon's Town</span>
                                </div>
                            </div>
                        </article>
                        <article class="review-card">
                            <div class="stars">★★★★★</div>
                            <p>Their emergency team saved our weekend after an unexpected engine failure. Professional, knowledgeable and incredibly fast.</p>
                            <div class="review-footer">
                                <div class="avatar">DT</div>
                                <div>
                                    <h4>David Thompson</h4>
                                    <span>Hout Bay</span>
                                </div>
                            </div>
                        </article>
                    </div>
                    <div class="ratings-summary">
                        <div class="rating-item">
                            <h3>4.9/5</h3>
                            <span>Average Rating</span>
                        </div>
                        <div class="rating-item">
                            <h3>200+</h3>
                            <span>Verified Clients</span>
                        </div>
                        <div class="rating-item">
                            <h3>98%</h3>
                            <span>Would Recommend</span>
                        </div>
                    </div>
                </div>
            </section>

        <!-- CONTACT -->
            <section class="contact" id="contact">
                <div class="container">
        
                    <div class="contact-header">
                        <div class="section-label">
                            <div class="line"></div>
                            <p>CONTACT US</p>
                        </div>
                        <h2>
                Let's Get Your
                            <span>Engine Running</span>
                        </h2>
                    </div>
        
                    <div class="contact-grid">
            
                        <div class="contact-left">
                            <p class="contact-text">
                    Whether you need routine maintenance,
                    emergency repairs or expert advice,
                    our marine engineers are ready to help.
                            </p>
                            <div class="contact-image">
                                <img src="/Assets/Images/Imgs_Used_In_UI_Designs/yamaha-f350-2024_8013.jpg" alt="MarineCore Workshop" />
                            </div>
                        </div>
            
                        <div class="contact-right">
                            <div class="contact-card">
                                <h4>Workshop</h4>
                                <p>Cape Town Harbour<br/>Western Cape<br/>South Africa</p>
                            </div>
                            <div class="contact-card">
                                <h4>Email</h4>
                                <p>info@marinecore.co.za</p>
                            </div>
                            <div class="contact-card">
                                <h4>Phone</h4>
                                <p>+27 21 555 1234</p>
                            </div>
                            <div class="contact-card">
                                <h4>Business Hours</h4>
                                <p>Monday - Sunday<br/>08:00</p>
                                <p>Response team available 24/7</p>
                            </div>
                        </div>
            
                    </div>
        
                </div>
            </section>

        <!-- FOOTER -->
            <footer class="footer">
                <div class="container footer-grid">
                    <div>
                        <h3>Marine Core</h3>
                        <p>Trusted marine engineering specialists serving South Africa since 2009.</p>
                    </div>
                    <div>
                        <h4>Navigation</h4>
                        <ul>
                            <li><a href="#mission">Mission</a></li>
                            <li><a href="#services">Services</a></li>
                            <li><a href="#why-us">Why Us</a></li>
                            <li><a href="#reviews">Reviews</a></li>
                            <li><a href="#contact">Contact</a></li>
                        </ul>
                    </div>
                    <div>
                        <h4>Services</h4>
                        <ul>
                            <li>Maintenance</li>
                            <li>Engine Repairs</li>
                            <li>OEM Parts</li>
                            <li>Emergency Support</li>
                            <li>Safety Inspections</li>
                        </ul>
                    </div>
               
                </div>
                <div class="footer-bottom">
                    <div class="container">
                    © 2026 Marine Core. All Rights Reserved.
                    </div>
                </div>
            </footer>

        </form>
    </body>
</html>
