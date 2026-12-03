using System.CodeDom.Compiler;
using AnalyticsWrapper;
using Android.Runtime;
using IAPAndroid;
using PixelCharacterAndroid;
using SEngineAndroid;
using SocialManager;
using Spring.Comms;
using TRC_Helper_Andriod;

namespace TinyNiceVikings;

[GeneratedCode("Xamarin.Android.Build.Tasks", "1.0.0.0")]
public class Resource
{
	public class Animation
	{
		public const int abc_fade_in = 2130771968;

		public const int abc_fade_out = 2130771969;

		public const int abc_grow_fade_in_from_bottom = 2130771970;

		public const int abc_popup_enter = 2130771971;

		public const int abc_popup_exit = 2130771972;

		public const int abc_shrink_fade_out_from_bottom = 2130771973;

		public const int abc_slide_in_bottom = 2130771974;

		public const int abc_slide_in_top = 2130771975;

		public const int abc_slide_out_bottom = 2130771976;

		public const int abc_slide_out_top = 2130771977;

		public const int abc_tooltip_enter = 2130771978;

		public const int abc_tooltip_exit = 2130771979;

		static Animation()
		{
			ResourceIdManager.UpdateIdValues();
		}

		private Animation()
		{
		}
	}

	public class Attribute
	{
		public const int actionBarDivider = 2130837504;

		public const int actionBarItemBackground = 2130837505;

		public const int actionBarPopupTheme = 2130837506;

		public const int actionBarSize = 2130837507;

		public const int actionBarSplitStyle = 2130837508;

		public const int actionBarStyle = 2130837509;

		public const int actionBarTabBarStyle = 2130837510;

		public const int actionBarTabStyle = 2130837511;

		public const int actionBarTabTextStyle = 2130837512;

		public const int actionBarTheme = 2130837513;

		public const int actionBarWidgetTheme = 2130837514;

		public const int actionButtonStyle = 2130837515;

		public const int actionDropDownStyle = 2130837516;

		public const int actionLayout = 2130837517;

		public const int actionMenuTextAppearance = 2130837518;

		public const int actionMenuTextColor = 2130837519;

		public const int actionModeBackground = 2130837520;

		public const int actionModeCloseButtonStyle = 2130837521;

		public const int actionModeCloseDrawable = 2130837522;

		public const int actionModeCopyDrawable = 2130837523;

		public const int actionModeCutDrawable = 2130837524;

		public const int actionModeFindDrawable = 2130837525;

		public const int actionModePasteDrawable = 2130837526;

		public const int actionModePopupWindowStyle = 2130837527;

		public const int actionModeSelectAllDrawable = 2130837528;

		public const int actionModeShareDrawable = 2130837529;

		public const int actionModeSplitBackground = 2130837530;

		public const int actionModeStyle = 2130837531;

		public const int actionModeWebSearchDrawable = 2130837532;

		public const int actionOverflowButtonStyle = 2130837533;

		public const int actionOverflowMenuStyle = 2130837534;

		public const int actionProviderClass = 2130837535;

		public const int actionViewClass = 2130837536;

		public const int activityChooserViewStyle = 2130837537;

		public const int adSize = 2130837538;

		public const int adSizes = 2130837539;

		public const int adUnitId = 2130837540;

		public const int ad_marker_color = 2130837541;

		public const int ad_marker_width = 2130837542;

		public const int alertDialogButtonGroupStyle = 2130837543;

		public const int alertDialogCenterButtons = 2130837544;

		public const int alertDialogStyle = 2130837545;

		public const int alertDialogTheme = 2130837546;

		public const int allowStacking = 2130837547;

		public const int alpha = 2130837548;

		public const int alphabeticModifiers = 2130837549;

		public const int arrowHeadLength = 2130837550;

		public const int arrowShaftLength = 2130837551;

		public const int autoCompleteTextViewStyle = 2130837552;

		public const int autoSizeMaxTextSize = 2130837553;

		public const int autoSizeMinTextSize = 2130837554;

		public const int autoSizePresetSizes = 2130837555;

		public const int autoSizeStepGranularity = 2130837556;

		public const int autoSizeTextType = 2130837557;

		public const int auto_show = 2130837558;

		public const int background = 2130837559;

		public const int backgroundSplit = 2130837560;

		public const int backgroundStacked = 2130837561;

		public const int backgroundTint = 2130837562;

		public const int backgroundTintMode = 2130837563;

		public const int barLength = 2130837564;

		public const int bar_height = 2130837565;

		public const int borderlessButtonStyle = 2130837566;

		public const int buffered_color = 2130837567;

		public const int buttonBarButtonStyle = 2130837568;

		public const int buttonBarNegativeButtonStyle = 2130837569;

		public const int buttonBarNeutralButtonStyle = 2130837570;

		public const int buttonBarPositiveButtonStyle = 2130837571;

		public const int buttonBarStyle = 2130837572;

		public const int buttonGravity = 2130837573;

		public const int buttonIconDimen = 2130837574;

		public const int buttonPanelSideLayout = 2130837575;

		public const int buttonSize = 2130837576;

		public const int buttonStyle = 2130837577;

		public const int buttonStyleSmall = 2130837578;

		public const int buttonTint = 2130837579;

		public const int buttonTintMode = 2130837580;

		public const int cardBackgroundColor = 2130837581;

		public const int cardCornerRadius = 2130837582;

		public const int cardElevation = 2130837583;

		public const int cardMaxElevation = 2130837584;

		public const int cardPreventCornerOverlap = 2130837585;

		public const int cardUseCompatPadding = 2130837586;

		public const int cardViewStyle = 2130837587;

		public const int checkboxStyle = 2130837588;

		public const int checkedTextViewStyle = 2130837589;

		public const int circleCrop = 2130837590;

		public const int closeIcon = 2130837591;

		public const int closeItemLayout = 2130837592;

		public const int collapseContentDescription = 2130837593;

		public const int collapseIcon = 2130837594;

		public const int color = 2130837595;

		public const int colorAccent = 2130837596;

		public const int colorBackgroundFloating = 2130837597;

		public const int colorButtonNormal = 2130837598;

		public const int colorControlActivated = 2130837599;

		public const int colorControlHighlight = 2130837600;

		public const int colorControlNormal = 2130837601;

		public const int colorError = 2130837602;

		public const int colorPrimary = 2130837603;

		public const int colorPrimaryDark = 2130837604;

		public const int colorScheme = 2130837605;

		public const int colorSwitchThumbNormal = 2130837606;

		public const int commitIcon = 2130837619;

		public const int com_facebook_auxiliary_view_position = 2130837607;

		public const int com_facebook_confirm_logout = 2130837608;

		public const int com_facebook_foreground_color = 2130837609;

		public const int com_facebook_horizontal_alignment = 2130837610;

		public const int com_facebook_is_cropped = 2130837611;

		public const int com_facebook_login_text = 2130837612;

		public const int com_facebook_logout_text = 2130837613;

		public const int com_facebook_object_id = 2130837614;

		public const int com_facebook_object_type = 2130837615;

		public const int com_facebook_preset_size = 2130837616;

		public const int com_facebook_style = 2130837617;

		public const int com_facebook_tooltip_mode = 2130837618;

		public const int contentDescription = 2130837620;

		public const int contentInsetEnd = 2130837621;

		public const int contentInsetEndWithActions = 2130837622;

		public const int contentInsetLeft = 2130837623;

		public const int contentInsetRight = 2130837624;

		public const int contentInsetStart = 2130837625;

		public const int contentInsetStartWithNavigation = 2130837626;

		public const int contentPadding = 2130837627;

		public const int contentPaddingBottom = 2130837628;

		public const int contentPaddingLeft = 2130837629;

		public const int contentPaddingRight = 2130837630;

		public const int contentPaddingTop = 2130837631;

		public const int controlBackground = 2130837632;

		public const int controller_layout_id = 2130837633;

		public const int coordinatorLayoutStyle = 2130837634;

		public const int customNavigationLayout = 2130837635;

		public const int defaultQueryHint = 2130837636;

		public const int default_artwork = 2130837637;

		public const int dialogCornerRadius = 2130837638;

		public const int dialogPreferredPadding = 2130837639;

		public const int dialogTheme = 2130837640;

		public const int displayOptions = 2130837641;

		public const int divider = 2130837642;

		public const int dividerHorizontal = 2130837643;

		public const int dividerPadding = 2130837644;

		public const int dividerVertical = 2130837645;

		public const int drawableSize = 2130837646;

		public const int drawerArrowStyle = 2130837647;

		public const int dropdownListPreferredItemHeight = 2130837649;

		public const int dropDownListViewStyle = 2130837648;

		public const int editTextBackground = 2130837650;

		public const int editTextColor = 2130837651;

		public const int editTextStyle = 2130837652;

		public const int elevation = 2130837653;

		public const int expandActivityOverflowButtonDrawable = 2130837654;

		public const int fastforward_increment = 2130837660;

		public const int fastScrollEnabled = 2130837655;

		public const int fastScrollHorizontalThumbDrawable = 2130837656;

		public const int fastScrollHorizontalTrackDrawable = 2130837657;

		public const int fastScrollVerticalThumbDrawable = 2130837658;

		public const int fastScrollVerticalTrackDrawable = 2130837659;

		public const int firstBaselineToTopHeight = 2130837661;

		public const int font = 2130837662;

		public const int fontFamily = 2130837663;

		public const int fontProviderAuthority = 2130837664;

		public const int fontProviderCerts = 2130837665;

		public const int fontProviderFetchStrategy = 2130837666;

		public const int fontProviderFetchTimeout = 2130837667;

		public const int fontProviderPackage = 2130837668;

		public const int fontProviderQuery = 2130837669;

		public const int fontStyle = 2130837670;

		public const int fontVariationSettings = 2130837671;

		public const int fontWeight = 2130837672;

		public const int gapBetweenBars = 2130837673;

		public const int goIcon = 2130837674;

		public const int height = 2130837675;

		public const int hideOnContentScroll = 2130837676;

		public const int hide_during_ads = 2130837677;

		public const int hide_on_touch = 2130837678;

		public const int homeAsUpIndicator = 2130837679;

		public const int homeLayout = 2130837680;

		public const int icon = 2130837681;

		public const int iconifiedByDefault = 2130837684;

		public const int iconTint = 2130837682;

		public const int iconTintMode = 2130837683;

		public const int imageAspectRatio = 2130837685;

		public const int imageAspectRatioAdjust = 2130837686;

		public const int imageButtonStyle = 2130837687;

		public const int indeterminateProgressStyle = 2130837688;

		public const int initialActivityCount = 2130837689;

		public const int isLightTheme = 2130837690;

		public const int itemPadding = 2130837691;

		public const int keep_content_on_player_reset = 2130837692;

		public const int keylines = 2130837693;

		public const int lastBaselineToBottomHeight = 2130837694;

		public const int layout = 2130837695;

		public const int layoutManager = 2130837696;

		public const int layout_anchor = 2130837697;

		public const int layout_anchorGravity = 2130837698;

		public const int layout_behavior = 2130837699;

		public const int layout_dodgeInsetEdges = 2130837700;

		public const int layout_insetEdge = 2130837701;

		public const int layout_keyline = 2130837702;

		public const int lineHeight = 2130837703;

		public const int listChoiceBackgroundIndicator = 2130837704;

		public const int listDividerAlertDialog = 2130837705;

		public const int listItemLayout = 2130837706;

		public const int listLayout = 2130837707;

		public const int listMenuViewStyle = 2130837708;

		public const int listPopupWindowStyle = 2130837709;

		public const int listPreferredItemHeight = 2130837710;

		public const int listPreferredItemHeightLarge = 2130837711;

		public const int listPreferredItemHeightSmall = 2130837712;

		public const int listPreferredItemPaddingLeft = 2130837713;

		public const int listPreferredItemPaddingRight = 2130837714;

		public const int logo = 2130837715;

		public const int logoDescription = 2130837716;

		public const int maxButtonHeight = 2130837717;

		public const int measureWithLargestChild = 2130837718;

		public const int multiChoiceItemLayout = 2130837719;

		public const int navigationContentDescription = 2130837720;

		public const int navigationIcon = 2130837721;

		public const int navigationMode = 2130837722;

		public const int numericModifiers = 2130837723;

		public const int overlapAnchor = 2130837724;

		public const int paddingBottomNoButtons = 2130837725;

		public const int paddingEnd = 2130837726;

		public const int paddingStart = 2130837727;

		public const int paddingTopNoTitle = 2130837728;

		public const int panelBackground = 2130837729;

		public const int panelMenuListTheme = 2130837730;

		public const int panelMenuListWidth = 2130837731;

		public const int played_ad_marker_color = 2130837732;

		public const int played_color = 2130837733;

		public const int player_layout_id = 2130837734;

		public const int popupMenuStyle = 2130837735;

		public const int popupTheme = 2130837736;

		public const int popupWindowStyle = 2130837737;

		public const int preserveIconSpacing = 2130837738;

		public const int progressBarPadding = 2130837739;

		public const int progressBarStyle = 2130837740;

		public const int queryBackground = 2130837741;

		public const int queryHint = 2130837742;

		public const int radioButtonStyle = 2130837743;

		public const int ratingBarStyle = 2130837744;

		public const int ratingBarStyleIndicator = 2130837745;

		public const int ratingBarStyleSmall = 2130837746;

		public const int repeat_toggle_modes = 2130837747;

		public const int resize_mode = 2130837748;

		public const int reverseLayout = 2130837749;

		public const int rewind_increment = 2130837750;

		public const int scopeUris = 2130837751;

		public const int scrubber_color = 2130837752;

		public const int scrubber_disabled_size = 2130837753;

		public const int scrubber_dragged_size = 2130837754;

		public const int scrubber_drawable = 2130837755;

		public const int scrubber_enabled_size = 2130837756;

		public const int searchHintIcon = 2130837757;

		public const int searchIcon = 2130837758;

		public const int searchViewStyle = 2130837759;

		public const int seekBarStyle = 2130837760;

		public const int selectableItemBackground = 2130837761;

		public const int selectableItemBackgroundBorderless = 2130837762;

		public const int showAsAction = 2130837763;

		public const int showDividers = 2130837764;

		public const int showText = 2130837765;

		public const int showTitle = 2130837766;

		public const int show_buffering = 2130837767;

		public const int show_shuffle_button = 2130837768;

		public const int show_timeout = 2130837769;

		public const int shutter_background_color = 2130837770;

		public const int singleChoiceItemLayout = 2130837771;

		public const int spanCount = 2130837772;

		public const int spinBars = 2130837773;

		public const int spinnerDropDownItemStyle = 2130837774;

		public const int spinnerStyle = 2130837775;

		public const int splitTrack = 2130837776;

		public const int srcCompat = 2130837777;

		public const int stackFromEnd = 2130837778;

		public const int state_above_anchor = 2130837779;

		public const int statusBarBackground = 2130837780;

		public const int subMenuArrow = 2130837781;

		public const int submitBackground = 2130837782;

		public const int subtitle = 2130837783;

		public const int subtitleTextAppearance = 2130837784;

		public const int subtitleTextColor = 2130837785;

		public const int subtitleTextStyle = 2130837786;

		public const int suggestionRowLayout = 2130837787;

		public const int surface_type = 2130837788;

		public const int switchMinWidth = 2130837789;

		public const int switchPadding = 2130837790;

		public const int switchStyle = 2130837791;

		public const int switchTextAppearance = 2130837792;

		public const int textAllCaps = 2130837793;

		public const int textAppearanceLargePopupMenu = 2130837794;

		public const int textAppearanceListItem = 2130837795;

		public const int textAppearanceListItemSecondary = 2130837796;

		public const int textAppearanceListItemSmall = 2130837797;

		public const int textAppearancePopupMenuHeader = 2130837798;

		public const int textAppearanceSearchResultSubtitle = 2130837799;

		public const int textAppearanceSearchResultTitle = 2130837800;

		public const int textAppearanceSmallPopupMenu = 2130837801;

		public const int textColorAlertDialogListItem = 2130837802;

		public const int textColorSearchUrl = 2130837803;

		public const int theme = 2130837804;

		public const int thickness = 2130837805;

		public const int thumbTextPadding = 2130837806;

		public const int thumbTint = 2130837807;

		public const int thumbTintMode = 2130837808;

		public const int tickMark = 2130837809;

		public const int tickMarkTint = 2130837810;

		public const int tickMarkTintMode = 2130837811;

		public const int tint = 2130837812;

		public const int tintMode = 2130837813;

		public const int title = 2130837814;

		public const int titleMargin = 2130837815;

		public const int titleMarginBottom = 2130837816;

		public const int titleMarginEnd = 2130837817;

		public const int titleMargins = 2130837820;

		public const int titleMarginStart = 2130837818;

		public const int titleMarginTop = 2130837819;

		public const int titleTextAppearance = 2130837821;

		public const int titleTextColor = 2130837822;

		public const int titleTextStyle = 2130837823;

		public const int toolbarNavigationButtonStyle = 2130837824;

		public const int toolbarStyle = 2130837825;

		public const int tooltipForegroundColor = 2130837826;

		public const int tooltipFrameBackground = 2130837827;

		public const int tooltipText = 2130837828;

		public const int touch_target_height = 2130837829;

		public const int track = 2130837830;

		public const int trackTint = 2130837831;

		public const int trackTintMode = 2130837832;

		public const int ttcIndex = 2130837833;

		public const int unplayed_color = 2130837834;

		public const int use_artwork = 2130837835;

		public const int use_controller = 2130837836;

		public const int viewInflaterClass = 2130837837;

		public const int voiceIcon = 2130837838;

		public const int windowActionBar = 2130837839;

		public const int windowActionBarOverlay = 2130837840;

		public const int windowActionModeOverlay = 2130837841;

		public const int windowFixedHeightMajor = 2130837842;

		public const int windowFixedHeightMinor = 2130837843;

		public const int windowFixedWidthMajor = 2130837844;

		public const int windowFixedWidthMinor = 2130837845;

		public const int windowMinWidthMajor = 2130837846;

		public const int windowMinWidthMinor = 2130837847;

		public const int windowNoTitle = 2130837848;

		static Attribute()
		{
			ResourceIdManager.UpdateIdValues();
		}

		private Attribute()
		{
		}
	}

	public class Boolean
	{
		public const int abc_action_bar_embed_tabs = 2130903040;

		public const int abc_allow_stacked_button_bar = 2130903041;

		public const int abc_config_actionMenuItemAllCaps = 2130903042;

		static Boolean()
		{
			ResourceIdManager.UpdateIdValues();
		}

		private Boolean()
		{
		}
	}

	public class Color
	{
		public const int abc_background_cache_hint_selector_material_dark = 2130968576;

		public const int abc_background_cache_hint_selector_material_light = 2130968577;

		public const int abc_btn_colored_borderless_text_material = 2130968578;

		public const int abc_btn_colored_text_material = 2130968579;

		public const int abc_color_highlight_material = 2130968580;

		public const int abc_hint_foreground_material_dark = 2130968581;

		public const int abc_hint_foreground_material_light = 2130968582;

		public const int abc_input_method_navigation_guard = 2130968583;

		public const int abc_primary_text_disable_only_material_dark = 2130968584;

		public const int abc_primary_text_disable_only_material_light = 2130968585;

		public const int abc_primary_text_material_dark = 2130968586;

		public const int abc_primary_text_material_light = 2130968587;

		public const int abc_search_url_text = 2130968588;

		public const int abc_search_url_text_normal = 2130968589;

		public const int abc_search_url_text_pressed = 2130968590;

		public const int abc_search_url_text_selected = 2130968591;

		public const int abc_secondary_text_material_dark = 2130968592;

		public const int abc_secondary_text_material_light = 2130968593;

		public const int abc_tint_btn_checkable = 2130968594;

		public const int abc_tint_default = 2130968595;

		public const int abc_tint_edittext = 2130968596;

		public const int abc_tint_seek_thumb = 2130968597;

		public const int abc_tint_spinner = 2130968598;

		public const int abc_tint_switch_track = 2130968599;

		public const int accent_material_dark = 2130968600;

		public const int accent_material_light = 2130968601;

		public const int background_floating_material_dark = 2130968602;

		public const int background_floating_material_light = 2130968603;

		public const int background_material_dark = 2130968604;

		public const int background_material_light = 2130968605;

		public const int bright_foreground_disabled_material_dark = 2130968606;

		public const int bright_foreground_disabled_material_light = 2130968607;

		public const int bright_foreground_inverse_material_dark = 2130968608;

		public const int bright_foreground_inverse_material_light = 2130968609;

		public const int bright_foreground_material_dark = 2130968610;

		public const int bright_foreground_material_light = 2130968611;

		public const int browser_actions_bg_grey = 2130968612;

		public const int browser_actions_divider_color = 2130968613;

		public const int browser_actions_text_color = 2130968614;

		public const int browser_actions_title_color = 2130968615;

		public const int button_material_dark = 2130968616;

		public const int button_material_light = 2130968617;

		public const int cardview_dark_background = 2130968618;

		public const int cardview_light_background = 2130968619;

		public const int cardview_shadow_end_color = 2130968620;

		public const int cardview_shadow_start_color = 2130968621;

		public const int common_google_signin_btn_text_dark = 2130968639;

		public const int common_google_signin_btn_text_dark_default = 2130968640;

		public const int common_google_signin_btn_text_dark_disabled = 2130968641;

		public const int common_google_signin_btn_text_dark_focused = 2130968642;

		public const int common_google_signin_btn_text_dark_pressed = 2130968643;

		public const int common_google_signin_btn_text_light = 2130968644;

		public const int common_google_signin_btn_text_light_default = 2130968645;

		public const int common_google_signin_btn_text_light_disabled = 2130968646;

		public const int common_google_signin_btn_text_light_focused = 2130968647;

		public const int common_google_signin_btn_text_light_pressed = 2130968648;

		public const int common_google_signin_btn_tint = 2130968649;

		public const int com_facebook_blue = 2130968622;

		public const int com_facebook_button_background_color = 2130968623;

		public const int com_facebook_button_background_color_disabled = 2130968624;

		public const int com_facebook_button_background_color_pressed = 2130968625;

		public const int com_facebook_button_send_background_color = 2130968626;

		public const int com_facebook_button_send_background_color_pressed = 2130968627;

		public const int com_facebook_button_text_color = 2130968628;

		public const int com_facebook_device_auth_text = 2130968629;

		public const int com_facebook_likeboxcountview_border_color = 2130968630;

		public const int com_facebook_likeboxcountview_text_color = 2130968631;

		public const int com_facebook_likeview_text_color = 2130968632;

		public const int com_facebook_messenger_blue = 2130968633;

		public const int com_facebook_primary_button_disabled_text_color = 2130968634;

		public const int com_facebook_primary_button_pressed_text_color = 2130968635;

		public const int com_facebook_primary_button_text_color = 2130968636;

		public const int com_facebook_send_button_text_color = 2130968637;

		public const int com_smart_login_code = 2130968638;

		public const int dim_foreground_disabled_material_dark = 2130968650;

		public const int dim_foreground_disabled_material_light = 2130968651;

		public const int dim_foreground_material_dark = 2130968652;

		public const int dim_foreground_material_light = 2130968653;

		public const int error_color_material_dark = 2130968654;

		public const int error_color_material_light = 2130968655;

		public const int exo_edit_mode_background_color = 2130968656;

		public const int exo_error_message_background_color = 2130968657;

		public const int foreground_material_dark = 2130968658;

		public const int foreground_material_light = 2130968659;

		public const int highlighted_text_material_dark = 2130968660;

		public const int highlighted_text_material_light = 2130968661;

		public const int hockeyapp_background_header = 2130968662;

		public const int hockeyapp_background_light = 2130968663;

		public const int hockeyapp_background_white = 2130968664;

		public const int hockeyapp_button_background = 2130968665;

		public const int hockeyapp_button_background_pressed = 2130968666;

		public const int hockeyapp_button_background_selected = 2130968667;

		public const int hockeyapp_text_black = 2130968668;

		public const int hockeyapp_text_light = 2130968669;

		public const int hockeyapp_text_normal = 2130968670;

		public const int hockeyapp_text_white = 2130968671;

		public const int material_blue_grey_800 = 2130968672;

		public const int material_blue_grey_900 = 2130968673;

		public const int material_blue_grey_950 = 2130968674;

		public const int material_deep_teal_200 = 2130968675;

		public const int material_deep_teal_500 = 2130968676;

		public const int material_grey_100 = 2130968677;

		public const int material_grey_300 = 2130968678;

		public const int material_grey_50 = 2130968679;

		public const int material_grey_600 = 2130968680;

		public const int material_grey_800 = 2130968681;

		public const int material_grey_850 = 2130968682;

		public const int material_grey_900 = 2130968683;

		public const int notification_action_color_filter = 2130968684;

		public const int notification_icon_bg_color = 2130968685;

		public const int notification_material_background_media_default_color = 2130968686;

		public const int primary_dark_material_dark = 2130968687;

		public const int primary_dark_material_light = 2130968688;

		public const int primary_material_dark = 2130968689;

		public const int primary_material_light = 2130968690;

		public const int primary_text_default_material_dark = 2130968691;

		public const int primary_text_default_material_light = 2130968692;

		public const int primary_text_disabled_material_dark = 2130968693;

		public const int primary_text_disabled_material_light = 2130968694;

		public const int ripple_material_dark = 2130968695;

		public const int ripple_material_light = 2130968696;

		public const int secondary_text_default_material_dark = 2130968697;

		public const int secondary_text_default_material_light = 2130968698;

		public const int secondary_text_disabled_material_dark = 2130968699;

		public const int secondary_text_disabled_material_light = 2130968700;

		public const int switch_thumb_disabled_material_dark = 2130968701;

		public const int switch_thumb_disabled_material_light = 2130968702;

		public const int switch_thumb_material_dark = 2130968703;

		public const int switch_thumb_material_light = 2130968704;

		public const int switch_thumb_normal_material_dark = 2130968705;

		public const int switch_thumb_normal_material_light = 2130968706;

		public const int tooltip_background_dark = 2130968707;

		public const int tooltip_background_light = 2130968708;

		static Color()
		{
			ResourceIdManager.UpdateIdValues();
		}

		private Color()
		{
		}
	}

	public class Dimension
	{
		public const int abc_action_bar_content_inset_material = 2131034112;

		public const int abc_action_bar_content_inset_with_nav = 2131034113;

		public const int abc_action_bar_default_height_material = 2131034114;

		public const int abc_action_bar_default_padding_end_material = 2131034115;

		public const int abc_action_bar_default_padding_start_material = 2131034116;

		public const int abc_action_bar_elevation_material = 2131034117;

		public const int abc_action_bar_icon_vertical_padding_material = 2131034118;

		public const int abc_action_bar_overflow_padding_end_material = 2131034119;

		public const int abc_action_bar_overflow_padding_start_material = 2131034120;

		public const int abc_action_bar_stacked_max_height = 2131034121;

		public const int abc_action_bar_stacked_tab_max_width = 2131034122;

		public const int abc_action_bar_subtitle_bottom_margin_material = 2131034123;

		public const int abc_action_bar_subtitle_top_margin_material = 2131034124;

		public const int abc_action_button_min_height_material = 2131034125;

		public const int abc_action_button_min_width_material = 2131034126;

		public const int abc_action_button_min_width_overflow_material = 2131034127;

		public const int abc_alert_dialog_button_bar_height = 2131034128;

		public const int abc_alert_dialog_button_dimen = 2131034129;

		public const int abc_button_inset_horizontal_material = 2131034130;

		public const int abc_button_inset_vertical_material = 2131034131;

		public const int abc_button_padding_horizontal_material = 2131034132;

		public const int abc_button_padding_vertical_material = 2131034133;

		public const int abc_cascading_menus_min_smallest_width = 2131034134;

		public const int abc_config_prefDialogWidth = 2131034135;

		public const int abc_control_corner_material = 2131034136;

		public const int abc_control_inset_material = 2131034137;

		public const int abc_control_padding_material = 2131034138;

		public const int abc_dialog_corner_radius_material = 2131034139;

		public const int abc_dialog_fixed_height_major = 2131034140;

		public const int abc_dialog_fixed_height_minor = 2131034141;

		public const int abc_dialog_fixed_width_major = 2131034142;

		public const int abc_dialog_fixed_width_minor = 2131034143;

		public const int abc_dialog_list_padding_bottom_no_buttons = 2131034144;

		public const int abc_dialog_list_padding_top_no_title = 2131034145;

		public const int abc_dialog_min_width_major = 2131034146;

		public const int abc_dialog_min_width_minor = 2131034147;

		public const int abc_dialog_padding_material = 2131034148;

		public const int abc_dialog_padding_top_material = 2131034149;

		public const int abc_dialog_title_divider_material = 2131034150;

		public const int abc_disabled_alpha_material_dark = 2131034151;

		public const int abc_disabled_alpha_material_light = 2131034152;

		public const int abc_dropdownitem_icon_width = 2131034153;

		public const int abc_dropdownitem_text_padding_left = 2131034154;

		public const int abc_dropdownitem_text_padding_right = 2131034155;

		public const int abc_edit_text_inset_bottom_material = 2131034156;

		public const int abc_edit_text_inset_horizontal_material = 2131034157;

		public const int abc_edit_text_inset_top_material = 2131034158;

		public const int abc_floating_window_z = 2131034159;

		public const int abc_list_item_padding_horizontal_material = 2131034160;

		public const int abc_panel_menu_list_width = 2131034161;

		public const int abc_progress_bar_height_material = 2131034162;

		public const int abc_search_view_preferred_height = 2131034163;

		public const int abc_search_view_preferred_width = 2131034164;

		public const int abc_seekbar_track_background_height_material = 2131034165;

		public const int abc_seekbar_track_progress_height_material = 2131034166;

		public const int abc_select_dialog_padding_start_material = 2131034167;

		public const int abc_switch_padding = 2131034168;

		public const int abc_text_size_body_1_material = 2131034169;

		public const int abc_text_size_body_2_material = 2131034170;

		public const int abc_text_size_button_material = 2131034171;

		public const int abc_text_size_caption_material = 2131034172;

		public const int abc_text_size_display_1_material = 2131034173;

		public const int abc_text_size_display_2_material = 2131034174;

		public const int abc_text_size_display_3_material = 2131034175;

		public const int abc_text_size_display_4_material = 2131034176;

		public const int abc_text_size_headline_material = 2131034177;

		public const int abc_text_size_large_material = 2131034178;

		public const int abc_text_size_medium_material = 2131034179;

		public const int abc_text_size_menu_header_material = 2131034180;

		public const int abc_text_size_menu_material = 2131034181;

		public const int abc_text_size_small_material = 2131034182;

		public const int abc_text_size_subhead_material = 2131034183;

		public const int abc_text_size_subtitle_material_toolbar = 2131034184;

		public const int abc_text_size_title_material = 2131034185;

		public const int abc_text_size_title_material_toolbar = 2131034186;

		public const int browser_actions_context_menu_max_width = 2131034187;

		public const int browser_actions_context_menu_min_padding = 2131034188;

		public const int cardview_compat_inset_shadow = 2131034189;

		public const int cardview_default_elevation = 2131034190;

		public const int cardview_default_radius = 2131034191;

		public const int compat_button_inset_horizontal_material = 2131034208;

		public const int compat_button_inset_vertical_material = 2131034209;

		public const int compat_button_padding_horizontal_material = 2131034210;

		public const int compat_button_padding_vertical_material = 2131034211;

		public const int compat_control_corner_material = 2131034212;

		public const int compat_notification_large_icon_max_height = 2131034213;

		public const int compat_notification_large_icon_max_width = 2131034214;

		public const int com_facebook_auth_dialog_corner_radius = 2131034192;

		public const int com_facebook_auth_dialog_corner_radius_oversized = 2131034193;

		public const int com_facebook_button_corner_radius = 2131034194;

		public const int com_facebook_button_login_corner_radius = 2131034195;

		public const int com_facebook_likeboxcountview_border_radius = 2131034196;

		public const int com_facebook_likeboxcountview_border_width = 2131034197;

		public const int com_facebook_likeboxcountview_caret_height = 2131034198;

		public const int com_facebook_likeboxcountview_caret_width = 2131034199;

		public const int com_facebook_likeboxcountview_text_padding = 2131034200;

		public const int com_facebook_likeboxcountview_text_size = 2131034201;

		public const int com_facebook_likeview_edge_padding = 2131034202;

		public const int com_facebook_likeview_internal_padding = 2131034203;

		public const int com_facebook_likeview_text_size = 2131034204;

		public const int com_facebook_profilepictureview_preset_size_large = 2131034205;

		public const int com_facebook_profilepictureview_preset_size_normal = 2131034206;

		public const int com_facebook_profilepictureview_preset_size_small = 2131034207;

		public const int disabled_alpha_material_dark = 2131034215;

		public const int disabled_alpha_material_light = 2131034216;

		public const int exo_media_button_height = 2131034217;

		public const int exo_media_button_width = 2131034218;

		public const int fastscroll_default_thickness = 2131034219;

		public const int fastscroll_margin = 2131034220;

		public const int fastscroll_minimum_range = 2131034221;

		public const int highlight_alpha_material_colored = 2131034222;

		public const int highlight_alpha_material_dark = 2131034223;

		public const int highlight_alpha_material_light = 2131034224;

		public const int hint_alpha_material_dark = 2131034225;

		public const int hint_alpha_material_light = 2131034226;

		public const int hint_pressed_alpha_material_dark = 2131034227;

		public const int hint_pressed_alpha_material_light = 2131034228;

		public const int item_touch_helper_max_drag_scroll_per_frame = 2131034229;

		public const int item_touch_helper_swipe_escape_max_velocity = 2131034230;

		public const int item_touch_helper_swipe_escape_velocity = 2131034231;

		public const int notification_action_icon_size = 2131034232;

		public const int notification_action_text_size = 2131034233;

		public const int notification_big_circle_margin = 2131034234;

		public const int notification_content_margin_start = 2131034235;

		public const int notification_large_icon_height = 2131034236;

		public const int notification_large_icon_width = 2131034237;

		public const int notification_main_column_padding_top = 2131034238;

		public const int notification_media_narrow_margin = 2131034239;

		public const int notification_right_icon_size = 2131034240;

		public const int notification_right_side_padding_top = 2131034241;

		public const int notification_small_icon_background_padding = 2131034242;

		public const int notification_small_icon_size_as_large = 2131034243;

		public const int notification_subtext_size = 2131034244;

		public const int notification_top_pad = 2131034245;

		public const int notification_top_pad_large_text = 2131034246;

		public const int subtitle_corner_radius = 2131034247;

		public const int subtitle_outline_width = 2131034248;

		public const int subtitle_shadow_offset = 2131034249;

		public const int subtitle_shadow_radius = 2131034250;

		public const int tooltip_corner_radius = 2131034251;

		public const int tooltip_horizontal_padding = 2131034252;

		public const int tooltip_margin = 2131034253;

		public const int tooltip_precise_anchor_extra_offset = 2131034254;

		public const int tooltip_precise_anchor_threshold = 2131034255;

		public const int tooltip_vertical_padding = 2131034256;

		public const int tooltip_y_offset_non_touch = 2131034257;

		public const int tooltip_y_offset_touch = 2131034258;

		static Dimension()
		{
			ResourceIdManager.UpdateIdValues();
		}

		private Dimension()
		{
		}
	}

	public class Drawable
	{
		public const int abc_ab_share_pack_mtrl_alpha = 2131099648;

		public const int abc_action_bar_item_background_material = 2131099649;

		public const int abc_btn_borderless_material = 2131099650;

		public const int abc_btn_check_material = 2131099651;

		public const int abc_btn_check_to_on_mtrl_000 = 2131099652;

		public const int abc_btn_check_to_on_mtrl_015 = 2131099653;

		public const int abc_btn_colored_material = 2131099654;

		public const int abc_btn_default_mtrl_shape = 2131099655;

		public const int abc_btn_radio_material = 2131099656;

		public const int abc_btn_radio_to_on_mtrl_000 = 2131099657;

		public const int abc_btn_radio_to_on_mtrl_015 = 2131099658;

		public const int abc_btn_switch_to_on_mtrl_00001 = 2131099659;

		public const int abc_btn_switch_to_on_mtrl_00012 = 2131099660;

		public const int abc_cab_background_internal_bg = 2131099661;

		public const int abc_cab_background_top_material = 2131099662;

		public const int abc_cab_background_top_mtrl_alpha = 2131099663;

		public const int abc_control_background_material = 2131099664;

		public const int abc_dialog_material_background = 2131099665;

		public const int abc_edit_text_material = 2131099666;

		public const int abc_ic_ab_back_material = 2131099667;

		public const int abc_ic_arrow_drop_right_black_24dp = 2131099668;

		public const int abc_ic_clear_material = 2131099669;

		public const int abc_ic_commit_search_api_mtrl_alpha = 2131099670;

		public const int abc_ic_go_search_api_material = 2131099671;

		public const int abc_ic_menu_copy_mtrl_am_alpha = 2131099672;

		public const int abc_ic_menu_cut_mtrl_alpha = 2131099673;

		public const int abc_ic_menu_overflow_material = 2131099674;

		public const int abc_ic_menu_paste_mtrl_am_alpha = 2131099675;

		public const int abc_ic_menu_selectall_mtrl_alpha = 2131099676;

		public const int abc_ic_menu_share_mtrl_alpha = 2131099677;

		public const int abc_ic_search_api_material = 2131099678;

		public const int abc_ic_star_black_16dp = 2131099679;

		public const int abc_ic_star_black_36dp = 2131099680;

		public const int abc_ic_star_black_48dp = 2131099681;

		public const int abc_ic_star_half_black_16dp = 2131099682;

		public const int abc_ic_star_half_black_36dp = 2131099683;

		public const int abc_ic_star_half_black_48dp = 2131099684;

		public const int abc_ic_voice_search_api_material = 2131099685;

		public const int abc_item_background_holo_dark = 2131099686;

		public const int abc_item_background_holo_light = 2131099687;

		public const int abc_list_divider_material = 2131099688;

		public const int abc_list_divider_mtrl_alpha = 2131099689;

		public const int abc_list_focused_holo = 2131099690;

		public const int abc_list_longpressed_holo = 2131099691;

		public const int abc_list_pressed_holo_dark = 2131099692;

		public const int abc_list_pressed_holo_light = 2131099693;

		public const int abc_list_selector_background_transition_holo_dark = 2131099694;

		public const int abc_list_selector_background_transition_holo_light = 2131099695;

		public const int abc_list_selector_disabled_holo_dark = 2131099696;

		public const int abc_list_selector_disabled_holo_light = 2131099697;

		public const int abc_list_selector_holo_dark = 2131099698;

		public const int abc_list_selector_holo_light = 2131099699;

		public const int abc_menu_hardkey_panel_mtrl_mult = 2131099700;

		public const int abc_popup_background_mtrl_mult = 2131099701;

		public const int abc_ratingbar_indicator_material = 2131099702;

		public const int abc_ratingbar_material = 2131099703;

		public const int abc_ratingbar_small_material = 2131099704;

		public const int abc_scrubber_control_off_mtrl_alpha = 2131099705;

		public const int abc_scrubber_control_to_pressed_mtrl_000 = 2131099706;

		public const int abc_scrubber_control_to_pressed_mtrl_005 = 2131099707;

		public const int abc_scrubber_primary_mtrl_alpha = 2131099708;

		public const int abc_scrubber_track_mtrl_alpha = 2131099709;

		public const int abc_seekbar_thumb_material = 2131099710;

		public const int abc_seekbar_tick_mark_material = 2131099711;

		public const int abc_seekbar_track_material = 2131099712;

		public const int abc_spinner_mtrl_am_alpha = 2131099713;

		public const int abc_spinner_textfield_background_material = 2131099714;

		public const int abc_switch_thumb_material = 2131099715;

		public const int abc_switch_track_mtrl_alpha = 2131099716;

		public const int abc_tab_indicator_material = 2131099717;

		public const int abc_tab_indicator_mtrl_alpha = 2131099718;

		public const int abc_textfield_activated_mtrl_alpha = 2131099726;

		public const int abc_textfield_default_mtrl_alpha = 2131099727;

		public const int abc_textfield_search_activated_mtrl_alpha = 2131099728;

		public const int abc_textfield_search_default_mtrl_alpha = 2131099729;

		public const int abc_textfield_search_material = 2131099730;

		public const int abc_text_cursor_material = 2131099719;

		public const int abc_text_select_handle_left_mtrl_dark = 2131099720;

		public const int abc_text_select_handle_left_mtrl_light = 2131099721;

		public const int abc_text_select_handle_middle_mtrl_dark = 2131099722;

		public const int abc_text_select_handle_middle_mtrl_light = 2131099723;

		public const int abc_text_select_handle_right_mtrl_dark = 2131099724;

		public const int abc_text_select_handle_right_mtrl_light = 2131099725;

		public const int abc_vector_test = 2131099731;

		public const int CloudSaveImage = 2131099732;

		public const int common_full_open_on_phone = 2131099756;

		public const int common_google_signin_btn_icon_dark = 2131099757;

		public const int common_google_signin_btn_icon_dark_focused = 2131099758;

		public const int common_google_signin_btn_icon_dark_normal = 2131099759;

		public const int common_google_signin_btn_icon_dark_normal_background = 2131099760;

		public const int common_google_signin_btn_icon_disabled = 2131099761;

		public const int common_google_signin_btn_icon_light = 2131099762;

		public const int common_google_signin_btn_icon_light_focused = 2131099763;

		public const int common_google_signin_btn_icon_light_normal = 2131099764;

		public const int common_google_signin_btn_icon_light_normal_background = 2131099765;

		public const int common_google_signin_btn_text_dark = 2131099766;

		public const int common_google_signin_btn_text_dark_focused = 2131099767;

		public const int common_google_signin_btn_text_dark_normal = 2131099768;

		public const int common_google_signin_btn_text_dark_normal_background = 2131099769;

		public const int common_google_signin_btn_text_disabled = 2131099770;

		public const int common_google_signin_btn_text_light = 2131099771;

		public const int common_google_signin_btn_text_light_focused = 2131099772;

		public const int common_google_signin_btn_text_light_normal = 2131099773;

		public const int common_google_signin_btn_text_light_normal_background = 2131099774;

		public const int com_facebook_auth_dialog_background = 2131099733;

		public const int com_facebook_auth_dialog_cancel_background = 2131099734;

		public const int com_facebook_auth_dialog_header_background = 2131099735;

		public const int com_facebook_button_background = 2131099736;

		public const int com_facebook_button_icon = 2131099737;

		public const int com_facebook_button_like_background = 2131099738;

		public const int com_facebook_button_like_icon_selected = 2131099739;

		public const int com_facebook_button_send_background = 2131099740;

		public const int com_facebook_button_send_icon_blue = 2131099741;

		public const int com_facebook_button_send_icon_white = 2131099742;

		public const int com_facebook_close = 2131099743;

		public const int com_facebook_favicon_blue = 2131099744;

		public const int com_facebook_profile_picture_blank_portrait = 2131099745;

		public const int com_facebook_profile_picture_blank_square = 2131099746;

		public const int com_facebook_send_button_icon = 2131099747;

		public const int com_facebook_tooltip_black_background = 2131099748;

		public const int com_facebook_tooltip_black_bottomnub = 2131099749;

		public const int com_facebook_tooltip_black_topnub = 2131099750;

		public const int com_facebook_tooltip_black_xout = 2131099751;

		public const int com_facebook_tooltip_blue_background = 2131099752;

		public const int com_facebook_tooltip_blue_bottomnub = 2131099753;

		public const int com_facebook_tooltip_blue_topnub = 2131099754;

		public const int com_facebook_tooltip_blue_xout = 2131099755;

		public const int exo_controls_fastforward = 2131099775;

		public const int exo_controls_fullscreen_enter = 2131099776;

		public const int exo_controls_fullscreen_exit = 2131099777;

		public const int exo_controls_next = 2131099778;

		public const int exo_controls_pause = 2131099779;

		public const int exo_controls_play = 2131099780;

		public const int exo_controls_previous = 2131099781;

		public const int exo_controls_repeat_all = 2131099782;

		public const int exo_controls_repeat_off = 2131099783;

		public const int exo_controls_repeat_one = 2131099784;

		public const int exo_controls_rewind = 2131099785;

		public const int exo_controls_shuffle = 2131099786;

		public const int exo_edit_mode_logo = 2131099787;

		public const int exo_icon_fastforward = 2131099788;

		public const int exo_icon_next = 2131099789;

		public const int exo_icon_pause = 2131099790;

		public const int exo_icon_play = 2131099791;

		public const int exo_icon_previous = 2131099792;

		public const int exo_icon_rewind = 2131099793;

		public const int exo_icon_stop = 2131099794;

		public const int exo_notification_fastforward = 2131099795;

		public const int exo_notification_next = 2131099796;

		public const int exo_notification_pause = 2131099797;

		public const int exo_notification_play = 2131099798;

		public const int exo_notification_previous = 2131099799;

		public const int exo_notification_rewind = 2131099800;

		public const int exo_notification_small_icon = 2131099801;

		public const int exo_notification_stop = 2131099802;

		public const int googleg_disabled_color_18 = 2131099803;

		public const int googleg_standard_color_18 = 2131099804;

		public const int hockeyapp_btn_background = 2131099805;

		public const int Icon = 2131099808;

		public const int ic_launcher_background = 2131099806;

		public const int ic_launcher_foreground = 2131099807;

		public const int messenger_bubble_large_blue = 2131099809;

		public const int messenger_bubble_large_white = 2131099810;

		public const int messenger_bubble_small_blue = 2131099811;

		public const int messenger_bubble_small_white = 2131099812;

		public const int messenger_button_blue_bg_round = 2131099813;

		public const int messenger_button_blue_bg_selector = 2131099814;

		public const int messenger_button_send_round_shadow = 2131099815;

		public const int messenger_button_white_bg_round = 2131099816;

		public const int messenger_button_white_bg_selector = 2131099817;

		public const int notification_action_background = 2131099818;

		public const int notification_bg = 2131099819;

		public const int notification_bg_low = 2131099820;

		public const int notification_bg_low_normal = 2131099821;

		public const int notification_bg_low_pressed = 2131099822;

		public const int notification_bg_normal = 2131099823;

		public const int notification_bg_normal_pressed = 2131099824;

		public const int notification_icon_background = 2131099825;

		public const int notification_template_icon_bg = 2131099826;

		public const int notification_template_icon_low_bg = 2131099827;

		public const int notification_tile_bg = 2131099828;

		public const int notify_panel_notification_icon_bg = 2131099829;

		public const int tooltip_frame_dark = 2131099830;

		public const int tooltip_frame_light = 2131099831;

		static Drawable()
		{
			ResourceIdManager.UpdateIdValues();
		}

		private Drawable()
		{
		}
	}

	public class Id
	{
		public const int action0 = 2131165193;

		public const int actions = 2131165211;

		public const int action_bar = 2131165194;

		public const int action_bar_activity_content = 2131165195;

		public const int action_bar_container = 2131165196;

		public const int action_bar_root = 2131165197;

		public const int action_bar_spinner = 2131165198;

		public const int action_bar_subtitle = 2131165199;

		public const int action_bar_title = 2131165200;

		public const int action_container = 2131165201;

		public const int action_context_bar = 2131165202;

		public const int action_divider = 2131165203;

		public const int action_image = 2131165204;

		public const int action_menu_divider = 2131165205;

		public const int action_menu_presenter = 2131165206;

		public const int action_mode_bar = 2131165207;

		public const int action_mode_bar_stub = 2131165208;

		public const int action_mode_close_button = 2131165209;

		public const int action_text = 2131165210;

		public const int activity_chooser_view_content = 2131165212;

		public const int add = 2131165213;

		public const int adjust_height = 2131165214;

		public const int adjust_width = 2131165215;

		public const int alertTitle = 2131165216;

		public const int all = 2131165217;

		public const int ALT = 2131165184;

		public const int always = 2131165218;

		public const int async = 2131165219;

		public const int auto = 2131165220;

		public const int automatic = 2131165221;

		public const int beginning = 2131165222;

		public const int blocking = 2131165223;

		public const int bottom = 2131165224;

		public const int box_count = 2131165225;

		public const int browser_actions_header_text = 2131165226;

		public const int browser_actions_menu_items = 2131165229;

		public const int browser_actions_menu_item_icon = 2131165227;

		public const int browser_actions_menu_item_text = 2131165228;

		public const int browser_actions_menu_view = 2131165230;

		public const int button = 2131165231;

		public const int buttonPanel = 2131165232;

		public const int button_add_response = 2131165233;

		public const int button_attachment = 2131165234;

		public const int button_login = 2131165235;

		public const int button_refresh = 2131165236;

		public const int button_send = 2131165237;

		public const int button_update = 2131165238;

		public const int cancel_action = 2131165239;

		public const int cancel_button = 2131165240;

		public const int center = 2131165241;

		public const int center_horizontal = 2131165242;

		public const int center_vertical = 2131165243;

		public const int ChatIcon = 2131165186;

		public const int ChatMainLayout = 2131165187;

		public const int checkbox = 2131165244;

		public const int chronometer = 2131165245;

		public const int clip_horizontal = 2131165246;

		public const int clip_vertical = 2131165247;

		public const int collapseActionView = 2131165248;

		public const int com_facebook_body_frame = 2131165249;

		public const int com_facebook_button_xout = 2131165250;

		public const int com_facebook_device_auth_instructions = 2131165251;

		public const int com_facebook_fragment_container = 2131165252;

		public const int com_facebook_login_fragment_progress_bar = 2131165253;

		public const int com_facebook_smart_instructions_0 = 2131165254;

		public const int com_facebook_smart_instructions_or = 2131165255;

		public const int com_facebook_tooltip_bubble_view_bottom_pointer = 2131165256;

		public const int com_facebook_tooltip_bubble_view_text_body = 2131165257;

		public const int com_facebook_tooltip_bubble_view_top_pointer = 2131165258;

		public const int confirmation_code = 2131165259;

		public const int content = 2131165260;

		public const int contentPanel = 2131165261;

		public const int CTRL = 2131165185;

		public const int custom = 2131165262;

		public const int customPanel = 2131165263;

		public const int dark = 2131165264;

		public const int decor_content_parent = 2131165265;

		public const int default_activity_button = 2131165266;

		public const int disableHome = 2131165267;

		public const int display_always = 2131165268;

		public const int edit_query = 2131165269;

		public const int end = 2131165270;

		public const int end_padder = 2131165271;

		public const int exo_ad_overlay = 2131165272;

		public const int exo_artwork = 2131165273;

		public const int exo_buffering = 2131165274;

		public const int exo_content_frame = 2131165275;

		public const int exo_controller = 2131165276;

		public const int exo_controller_placeholder = 2131165277;

		public const int exo_duration = 2131165278;

		public const int exo_error_message = 2131165279;

		public const int exo_ffwd = 2131165280;

		public const int exo_next = 2131165281;

		public const int exo_overlay = 2131165282;

		public const int exo_pause = 2131165283;

		public const int exo_play = 2131165284;

		public const int exo_position = 2131165285;

		public const int exo_prev = 2131165286;

		public const int exo_progress = 2131165287;

		public const int exo_repeat_toggle = 2131165288;

		public const int exo_rew = 2131165289;

		public const int exo_shuffle = 2131165290;

		public const int exo_shutter = 2131165291;

		public const int exo_subtitles = 2131165292;

		public const int exo_track_selection_view = 2131165293;

		public const int expanded_menu = 2131165295;

		public const int expand_activities_button = 2131165294;

		public const int fill = 2131165296;

		public const int fill_horizontal = 2131165297;

		public const int fill_vertical = 2131165298;

		public const int fit = 2131165299;

		public const int fixed_height = 2131165300;

		public const int fixed_width = 2131165301;

		public const int forever = 2131165302;

		public const int FUNCTION = 2131165188;

		public const int group_divider = 2131165303;

		public const int home = 2131165304;

		public const int homeAsUp = 2131165305;

		public const int icon = 2131165306;

		public const int icon_group = 2131165307;

		public const int icon_only = 2131165308;

		public const int ifRoom = 2131165309;

		public const int image = 2131165310;

		public const int info = 2131165311;

		public const int inline = 2131165312;

		public const int input_email = 2131165313;

		public const int input_message = 2131165314;

		public const int input_name = 2131165315;

		public const int input_password = 2131165316;

		public const int input_subject = 2131165317;

		public const int italic = 2131165318;

		public const int item_touch_helper_previous_elevation = 2131165319;

		public const int label_author = 2131165320;

		public const int label_date = 2131165321;

		public const int label_last_updated = 2131165322;

		public const int label_message = 2131165323;

		public const int label_text = 2131165324;

		public const int label_title = 2131165325;

		public const int label_version = 2131165326;

		public const int large = 2131165327;

		public const int left = 2131165328;

		public const int light = 2131165329;

		public const int line1 = 2131165330;

		public const int line3 = 2131165331;

		public const int listMode = 2131165332;

		public const int list_attachments = 2131165333;

		public const int list_feedback_messages = 2131165334;

		public const int list_item = 2131165335;

		public const int media_actions = 2131165336;

		public const int message = 2131165337;

		public const int messenger_send_button = 2131165338;

		public const int META = 2131165189;

		public const int middle = 2131165339;

		public const int MsgText = 2131165190;

		public const int multiply = 2131165340;

		public const int never = 2131165341;

		public const int never_display = 2131165342;

		public const int none = 2131165343;

		public const int normal = 2131165344;

		public const int notification_background = 2131165345;

		public const int notification_main_column = 2131165346;

		public const int notification_main_column_container = 2131165347;

		public const int one = 2131165348;

		public const int open_graph = 2131165349;

		public const int page = 2131165350;

		public const int parentPanel = 2131165351;

		public const int progress_bar = 2131165352;

		public const int progress_circular = 2131165353;

		public const int progress_horizontal = 2131165354;

		public const int radio = 2131165355;

		public const int right = 2131165356;

		public const int right_icon = 2131165357;

		public const int right_side = 2131165358;

		public const int screen = 2131165359;

		public const int scrollIndicatorDown = 2131165360;

		public const int scrollIndicatorUp = 2131165361;

		public const int scrollView = 2131165362;

		public const int search_badge = 2131165363;

		public const int search_bar = 2131165364;

		public const int search_button = 2131165365;

		public const int search_close_btn = 2131165366;

		public const int search_edit_frame = 2131165367;

		public const int search_go_btn = 2131165368;

		public const int search_mag_icon = 2131165369;

		public const int search_plate = 2131165370;

		public const int search_src_text = 2131165371;

		public const int search_voice_btn = 2131165372;

		public const int select_dialog_listview = 2131165373;

		public const int SHIFT = 2131165191;

		public const int shortcut = 2131165374;

		public const int showCustom = 2131165375;

		public const int showHome = 2131165376;

		public const int showTitle = 2131165377;

		public const int small = 2131165378;

		public const int spacer = 2131165379;

		public const int spherical_view = 2131165380;

		public const int split_action_bar = 2131165381;

		public const int src_atop = 2131165382;

		public const int src_in = 2131165383;

		public const int src_over = 2131165384;

		public const int standard = 2131165385;

		public const int start = 2131165386;

		public const int status_bar_latest_event_content = 2131165387;

		public const int submenuarrow = 2131165388;

		public const int submit_area = 2131165389;

		public const int surface_view = 2131165390;

		public const int SYM = 2131165192;

		public const int tabMode = 2131165391;

		public const int tag_transition_group = 2131165392;

		public const int tag_unhandled_key_event_manager = 2131165393;

		public const int tag_unhandled_key_listeners = 2131165394;

		public const int text = 2131165395;

		public const int text2 = 2131165396;

		public const int textSpacerNoButtons = 2131165397;

		public const int textSpacerNoTitle = 2131165398;

		public const int texture_view = 2131165400;

		public const int text_headline = 2131165399;

		public const int time = 2131165401;

		public const int title = 2131165402;

		public const int titleDividerNoCustom = 2131165403;

		public const int title_template = 2131165404;

		public const int top = 2131165405;

		public const int topPanel = 2131165406;

		public const int uniform = 2131165407;

		public const int unknown = 2131165408;

		public const int up = 2131165409;

		public const int useLogo = 2131165410;

		public const int view_header = 2131165411;

		public const int web_update_details = 2131165412;

		public const int when_playing = 2131165413;

		public const int wide = 2131165414;

		public const int withText = 2131165415;

		public const int wrapper_attachments = 2131165417;

		public const int wrapper_feedback = 2131165418;

		public const int wrapper_feedback_scroll = 2131165419;

		public const int wrapper_messages = 2131165420;

		public const int wrapper_messages_buttons = 2131165421;

		public const int wrap_content = 2131165416;

		public const int zoom = 2131165422;

		static Id()
		{
			ResourceIdManager.UpdateIdValues();
		}

		private Id()
		{
		}
	}

	public class Integer
	{
		public const int abc_config_activityDefaultDur = 2131230720;

		public const int abc_config_activityShortDur = 2131230721;

		public const int cancel_button_image_alpha = 2131230722;

		public const int config_tooltipAnimTime = 2131230723;

		public const int google_play_services_version = 2131230724;

		public const int status_bar_notification_info_maxnum = 2131230725;

		static Integer()
		{
			ResourceIdManager.UpdateIdValues();
		}

		private Integer()
		{
		}
	}

	public class Layout
	{
		public const int abc_action_bar_title_item = 2131296256;

		public const int abc_action_bar_up_container = 2131296257;

		public const int abc_action_menu_item_layout = 2131296258;

		public const int abc_action_menu_layout = 2131296259;

		public const int abc_action_mode_bar = 2131296260;

		public const int abc_action_mode_close_item_material = 2131296261;

		public const int abc_activity_chooser_view = 2131296262;

		public const int abc_activity_chooser_view_list_item = 2131296263;

		public const int abc_alert_dialog_button_bar_material = 2131296264;

		public const int abc_alert_dialog_material = 2131296265;

		public const int abc_alert_dialog_title_material = 2131296266;

		public const int abc_cascading_menu_item_layout = 2131296267;

		public const int abc_dialog_title_material = 2131296268;

		public const int abc_expanded_menu_layout = 2131296269;

		public const int abc_list_menu_item_checkbox = 2131296270;

		public const int abc_list_menu_item_icon = 2131296271;

		public const int abc_list_menu_item_layout = 2131296272;

		public const int abc_list_menu_item_radio = 2131296273;

		public const int abc_popup_menu_header_item_layout = 2131296274;

		public const int abc_popup_menu_item_layout = 2131296275;

		public const int abc_screen_content_include = 2131296276;

		public const int abc_screen_simple = 2131296277;

		public const int abc_screen_simple_overlay_action_mode = 2131296278;

		public const int abc_screen_toolbar = 2131296279;

		public const int abc_search_dropdown_item_icons_2line = 2131296280;

		public const int abc_search_view = 2131296281;

		public const int abc_select_dialog_material = 2131296282;

		public const int abc_tooltip = 2131296283;

		public const int browser_actions_context_menu_page = 2131296284;

		public const int browser_actions_context_menu_row = 2131296285;

		public const int com_facebook_activity_layout = 2131296286;

		public const int com_facebook_device_auth_dialog_fragment = 2131296287;

		public const int com_facebook_login_fragment = 2131296288;

		public const int com_facebook_smart_device_dialog_fragment = 2131296289;

		public const int com_facebook_tooltip_bubble = 2131296290;

		public const int exo_list_divider = 2131296291;

		public const int exo_playback_control_view = 2131296292;

		public const int exo_player_control_view = 2131296293;

		public const int exo_player_view = 2131296294;

		public const int exo_simple_player_view = 2131296295;

		public const int exo_track_selection_dialog = 2131296296;

		public const int hockeyapp_activity_expiry_info = 2131296297;

		public const int hockeyapp_activity_feedback = 2131296298;

		public const int hockeyapp_activity_login = 2131296299;

		public const int hockeyapp_activity_update = 2131296300;

		public const int hockeyapp_fragment_update = 2131296301;

		public const int hockeyapp_view_feedback_message = 2131296302;

		public const int messenger_button_send_blue_large = 2131296303;

		public const int messenger_button_send_blue_round = 2131296304;

		public const int messenger_button_send_blue_small = 2131296305;

		public const int messenger_button_send_white_large = 2131296306;

		public const int messenger_button_send_white_round = 2131296307;

		public const int messenger_button_send_white_small = 2131296308;

		public const int notification_action = 2131296309;

		public const int notification_action_tombstone = 2131296310;

		public const int notification_media_action = 2131296311;

		public const int notification_media_cancel_action = 2131296312;

		public const int notification_template_big_media = 2131296313;

		public const int notification_template_big_media_custom = 2131296314;

		public const int notification_template_big_media_narrow = 2131296315;

		public const int notification_template_big_media_narrow_custom = 2131296316;

		public const int notification_template_custom_big = 2131296317;

		public const int notification_template_icon_group = 2131296318;

		public const int notification_template_lines_media = 2131296319;

		public const int notification_template_media = 2131296320;

		public const int notification_template_media_custom = 2131296321;

		public const int notification_template_part_chronometer = 2131296322;

		public const int notification_template_part_time = 2131296323;

		public const int PopUpLayout = 2131296324;

		public const int select_dialog_item_material = 2131296325;

		public const int select_dialog_multichoice_material = 2131296326;

		public const int select_dialog_singlechoice_material = 2131296327;

		public const int support_simple_spinner_dropdown_item = 2131296328;

		static Layout()
		{
			ResourceIdManager.UpdateIdValues();
		}

		private Layout()
		{
		}
	}

	public class Mipmap
	{
		public const int ic_launcher = 2131361792;

		static Mipmap()
		{
			ResourceIdManager.UpdateIdValues();
		}

		private Mipmap()
		{
		}
	}

	public class String
	{
		public const int abc_action_bar_home_description = 2131427330;

		public const int abc_action_bar_up_description = 2131427331;

		public const int abc_action_menu_overflow_description = 2131427332;

		public const int abc_action_mode_done = 2131427333;

		public const int abc_activitychooserview_choose_application = 2131427335;

		public const int abc_activity_chooser_view_see_all = 2131427334;

		public const int abc_capital_off = 2131427336;

		public const int abc_capital_on = 2131427337;

		public const int abc_font_family_body_1_material = 2131427338;

		public const int abc_font_family_body_2_material = 2131427339;

		public const int abc_font_family_button_material = 2131427340;

		public const int abc_font_family_caption_material = 2131427341;

		public const int abc_font_family_display_1_material = 2131427342;

		public const int abc_font_family_display_2_material = 2131427343;

		public const int abc_font_family_display_3_material = 2131427344;

		public const int abc_font_family_display_4_material = 2131427345;

		public const int abc_font_family_headline_material = 2131427346;

		public const int abc_font_family_menu_material = 2131427347;

		public const int abc_font_family_subhead_material = 2131427348;

		public const int abc_font_family_title_material = 2131427349;

		public const int abc_menu_alt_shortcut_label = 2131427350;

		public const int abc_menu_ctrl_shortcut_label = 2131427351;

		public const int abc_menu_delete_shortcut_label = 2131427352;

		public const int abc_menu_enter_shortcut_label = 2131427353;

		public const int abc_menu_function_shortcut_label = 2131427354;

		public const int abc_menu_meta_shortcut_label = 2131427355;

		public const int abc_menu_shift_shortcut_label = 2131427356;

		public const int abc_menu_space_shortcut_label = 2131427357;

		public const int abc_menu_sym_shortcut_label = 2131427358;

		public const int abc_prepend_shortcut_label = 2131427359;

		public const int abc_searchview_description_clear = 2131427361;

		public const int abc_searchview_description_query = 2131427362;

		public const int abc_searchview_description_search = 2131427363;

		public const int abc_searchview_description_submit = 2131427364;

		public const int abc_searchview_description_voice = 2131427365;

		public const int abc_search_hint = 2131427360;

		public const int abc_shareactionprovider_share_with = 2131427366;

		public const int abc_shareactionprovider_share_with_application = 2131427367;

		public const int abc_toolbar_collapse_description = 2131427368;

		public const int ApplicationName = 2131427328;

		public const int app_name = 2131427369;

		public const int common_google_play_services_enable_button = 2131427393;

		public const int common_google_play_services_enable_text = 2131427394;

		public const int common_google_play_services_enable_title = 2131427395;

		public const int common_google_play_services_install_button = 2131427396;

		public const int common_google_play_services_install_text = 2131427397;

		public const int common_google_play_services_install_title = 2131427398;

		public const int common_google_play_services_notification_channel_name = 2131427399;

		public const int common_google_play_services_notification_ticker = 2131427400;

		public const int common_google_play_services_unknown_issue = 2131427401;

		public const int common_google_play_services_unsupported_text = 2131427402;

		public const int common_google_play_services_update_button = 2131427403;

		public const int common_google_play_services_update_text = 2131427404;

		public const int common_google_play_services_update_title = 2131427405;

		public const int common_google_play_services_updating_text = 2131427406;

		public const int common_google_play_services_wear_update_text = 2131427407;

		public const int common_open_on_phone = 2131427408;

		public const int common_signin_button_text = 2131427409;

		public const int common_signin_button_text_long = 2131427410;

		public const int com_facebook_device_auth_instructions = 2131427370;

		public const int com_facebook_image_download_unknown_error = 2131427371;

		public const int com_facebook_internet_permission_error_message = 2131427372;

		public const int com_facebook_internet_permission_error_title = 2131427373;

		public const int com_facebook_like_button_liked = 2131427374;

		public const int com_facebook_like_button_not_liked = 2131427375;

		public const int com_facebook_loading = 2131427376;

		public const int com_facebook_loginview_cancel_action = 2131427377;

		public const int com_facebook_loginview_logged_in_as = 2131427383;

		public const int com_facebook_loginview_logged_in_using_facebook = 2131427384;

		public const int com_facebook_loginview_log_in_button = 2131427378;

		public const int com_facebook_loginview_log_in_button_continue = 2131427379;

		public const int com_facebook_loginview_log_in_button_long = 2131427380;

		public const int com_facebook_loginview_log_out_action = 2131427381;

		public const int com_facebook_loginview_log_out_button = 2131427382;

		public const int com_facebook_send_button_text = 2131427385;

		public const int com_facebook_share_button_text = 2131427386;

		public const int com_facebook_smart_device_instructions = 2131427387;

		public const int com_facebook_smart_device_instructions_or = 2131427388;

		public const int com_facebook_smart_login_confirmation_cancel = 2131427389;

		public const int com_facebook_smart_login_confirmation_continue_as = 2131427390;

		public const int com_facebook_smart_login_confirmation_title = 2131427391;

		public const int com_facebook_tooltip_default = 2131427392;

		public const int default_web_client_id = 2131427411;

		public const int exo_controls_fastforward_description = 2131427412;

		public const int exo_controls_fullscreen_description = 2131427413;

		public const int exo_controls_next_description = 2131427414;

		public const int exo_controls_pause_description = 2131427415;

		public const int exo_controls_play_description = 2131427416;

		public const int exo_controls_previous_description = 2131427417;

		public const int exo_controls_repeat_all_description = 2131427418;

		public const int exo_controls_repeat_off_description = 2131427419;

		public const int exo_controls_repeat_one_description = 2131427420;

		public const int exo_controls_rewind_description = 2131427421;

		public const int exo_controls_shuffle_description = 2131427422;

		public const int exo_controls_stop_description = 2131427423;

		public const int exo_download_completed = 2131427424;

		public const int exo_download_description = 2131427425;

		public const int exo_download_downloading = 2131427426;

		public const int exo_download_failed = 2131427427;

		public const int exo_download_notification_channel_name = 2131427428;

		public const int exo_download_removing = 2131427429;

		public const int exo_item_list = 2131427430;

		public const int exo_track_bitrate = 2131427431;

		public const int exo_track_mono = 2131427432;

		public const int exo_track_resolution = 2131427433;

		public const int exo_track_selection_auto = 2131427434;

		public const int exo_track_selection_none = 2131427435;

		public const int exo_track_selection_title_audio = 2131427436;

		public const int exo_track_selection_title_text = 2131427437;

		public const int exo_track_selection_title_video = 2131427438;

		public const int exo_track_stereo = 2131427439;

		public const int exo_track_surround = 2131427440;

		public const int exo_track_surround_5_point_1 = 2131427441;

		public const int exo_track_surround_7_point_1 = 2131427442;

		public const int exo_track_unknown = 2131427443;

		public const int facebook_app_id = 2131427444;

		public const int firebase_database_url = 2131427445;

		public const int gcm_defaultSenderId = 2131427446;

		public const int google_api_key = 2131427447;

		public const int google_app_id = 2131427448;

		public const int google_crash_reporting_api_key = 2131427449;

		public const int google_game_app_id = 2131427450;

		public const int google_game_leader_achieve = 2131427451;

		public const int google_storage_bucket = 2131427452;

		public const int hello = 2131427453;

		public const int Hello = 2131427329;

		public const int hockeyapp_crash_dialog_app_name_fallback = 2131427455;

		public const int hockeyapp_crash_dialog_message = 2131427456;

		public const int hockeyapp_crash_dialog_negative_button = 2131427457;

		public const int hockeyapp_crash_dialog_neutral_button = 2131427458;

		public const int hockeyapp_crash_dialog_positive_button = 2131427459;

		public const int hockeyapp_crash_dialog_title = 2131427460;

		public const int hockeyapp_dialog_error_message = 2131427461;

		public const int hockeyapp_dialog_error_title = 2131427462;

		public const int hockeyapp_dialog_negative_button = 2131427463;

		public const int hockeyapp_dialog_positive_button = 2131427464;

		public const int hockeyapp_download_failed_dialog_message = 2131427465;

		public const int hockeyapp_download_failed_dialog_negative_button = 2131427466;

		public const int hockeyapp_download_failed_dialog_positive_button = 2131427467;

		public const int hockeyapp_download_failed_dialog_title = 2131427468;

		public const int hockeyapp_error_no_network_message = 2131427469;

		public const int hockeyapp_expiry_info_text = 2131427470;

		public const int hockeyapp_expiry_info_title = 2131427471;

		public const int hockeyapp_feedback_attachment_added = 2131427474;

		public const int hockeyapp_feedback_attachment_button_text = 2131427475;

		public const int hockeyapp_feedback_attachment_error = 2131427476;

		public const int hockeyapp_feedback_attachment_loading = 2131427477;

		public const int hockeyapp_feedback_attachment_removed = 2131427479;

		public const int hockeyapp_feedback_attachment_remove_description = 2131427478;

		public const int hockeyapp_feedback_attach_file = 2131427472;

		public const int hockeyapp_feedback_attach_picture = 2131427473;

		public const int hockeyapp_feedback_email_hint = 2131427480;

		public const int hockeyapp_feedback_email_hint_required = 2131427481;

		public const int hockeyapp_feedback_failed_text = 2131427482;

		public const int hockeyapp_feedback_failed_title = 2131427483;

		public const int hockeyapp_feedback_fetching_feedback_text = 2131427484;

		public const int hockeyapp_feedback_generic_error = 2131427485;

		public const int hockeyapp_feedback_last_updated_text = 2131427486;

		public const int hockeyapp_feedback_max_attachments_allowed = 2131427487;

		public const int hockeyapp_feedback_message_hint = 2131427488;

		public const int hockeyapp_feedback_message_hint_required = 2131427489;

		public const int hockeyapp_feedback_name_hint = 2131427490;

		public const int hockeyapp_feedback_name_hint_required = 2131427491;

		public const int hockeyapp_feedback_refresh_button_text = 2131427492;

		public const int hockeyapp_feedback_response_button_text = 2131427493;

		public const int hockeyapp_feedback_select_file = 2131427494;

		public const int hockeyapp_feedback_select_picture = 2131427495;

		public const int hockeyapp_feedback_sending_feedback_text = 2131427499;

		public const int hockeyapp_feedback_send_button_text = 2131427496;

		public const int hockeyapp_feedback_send_generic_error = 2131427497;

		public const int hockeyapp_feedback_send_network_error = 2131427498;

		public const int hockeyapp_feedback_sent_toast = 2131427500;

		public const int hockeyapp_feedback_subject_hint = 2131427501;

		public const int hockeyapp_feedback_subject_hint_required = 2131427502;

		public const int hockeyapp_feedback_title = 2131427503;

		public const int hockeyapp_feedback_validate_email_empty = 2131427504;

		public const int hockeyapp_feedback_validate_email_error = 2131427505;

		public const int hockeyapp_feedback_validate_name_error = 2131427506;

		public const int hockeyapp_feedback_validate_subject_error = 2131427507;

		public const int hockeyapp_feedback_validate_text_error = 2131427508;

		public const int hockeyapp_login_email_hint = 2131427509;

		public const int hockeyapp_login_email_hint_required = 2131427510;

		public const int hockeyapp_login_headline_text = 2131427511;

		public const int hockeyapp_login_headline_text_email_only = 2131427512;

		public const int hockeyapp_login_login_button_text = 2131427513;

		public const int hockeyapp_login_missing_credentials_toast = 2131427514;

		public const int hockeyapp_login_password_hint = 2131427515;

		public const int hockeyapp_login_password_hint_required = 2131427516;

		public const int hockeyapp_paint_dialog_message = 2131427517;

		public const int hockeyapp_paint_dialog_negative_button = 2131427518;

		public const int hockeyapp_paint_dialog_neutral_button = 2131427519;

		public const int hockeyapp_paint_dialog_positive_button = 2131427520;

		public const int hockeyapp_paint_indicator_toast = 2131427521;

		public const int hockeyapp_paint_menu_clear = 2131427522;

		public const int hockeyapp_paint_menu_save = 2131427523;

		public const int hockeyapp_paint_menu_undo = 2131427524;

		public const int hockeyapp_permission_dialog_negative_button = 2131427525;

		public const int hockeyapp_permission_dialog_positive_button = 2131427526;

		public const int hockeyapp_permission_update_message = 2131427527;

		public const int hockeyapp_permission_update_title = 2131427528;

		public const int hockeyapp_update_button = 2131427529;

		public const int hockeyapp_update_dialog_message = 2131427530;

		public const int hockeyapp_update_dialog_negative_button = 2131427531;

		public const int hockeyapp_update_dialog_positive_button = 2131427532;

		public const int hockeyapp_update_dialog_title = 2131427533;

		public const int hockeyapp_update_mandatory_toast = 2131427534;

		public const int hockeyapp_update_version_details_label = 2131427535;

		public const int hockey_id = 2131427454;

		public const int library_name = 2131427536;

		public const int messenger_send_button_text = 2131427537;

		public const int project_id = 2131427538;

		public const int s1 = 2131427539;

		public const int s2 = 2131427540;

		public const int s3 = 2131427541;

		public const int s4 = 2131427542;

		public const int s5 = 2131427543;

		public const int s6 = 2131427544;

		public const int s7 = 2131427545;

		public const int search_menu_title = 2131427546;

		public const int status_bar_notification_info_overflow = 2131427547;

		static String()
		{
			ResourceIdManager.UpdateIdValues();
		}

		private String()
		{
		}
	}

	public class Style
	{
		public const int AlertDialog_AppCompat = 2131492864;

		public const int AlertDialog_AppCompat_Light = 2131492865;

		public const int Animation_AppCompat_Dialog = 2131492866;

		public const int Animation_AppCompat_DropDownUp = 2131492867;

		public const int Animation_AppCompat_Tooltip = 2131492868;

		public const int Base_AlertDialog_AppCompat = 2131492869;

		public const int Base_AlertDialog_AppCompat_Light = 2131492870;

		public const int Base_Animation_AppCompat_Dialog = 2131492871;

		public const int Base_Animation_AppCompat_DropDownUp = 2131492872;

		public const int Base_Animation_AppCompat_Tooltip = 2131492873;

		public const int Base_CardView = 2131492874;

		public const int Base_DialogWindowTitleBackground_AppCompat = 2131492876;

		public const int Base_DialogWindowTitle_AppCompat = 2131492875;

		public const int Base_TextAppearance_AppCompat = 2131492877;

		public const int Base_TextAppearance_AppCompat_Body1 = 2131492878;

		public const int Base_TextAppearance_AppCompat_Body2 = 2131492879;

		public const int Base_TextAppearance_AppCompat_Button = 2131492880;

		public const int Base_TextAppearance_AppCompat_Caption = 2131492881;

		public const int Base_TextAppearance_AppCompat_Display1 = 2131492882;

		public const int Base_TextAppearance_AppCompat_Display2 = 2131492883;

		public const int Base_TextAppearance_AppCompat_Display3 = 2131492884;

		public const int Base_TextAppearance_AppCompat_Display4 = 2131492885;

		public const int Base_TextAppearance_AppCompat_Headline = 2131492886;

		public const int Base_TextAppearance_AppCompat_Inverse = 2131492887;

		public const int Base_TextAppearance_AppCompat_Large = 2131492888;

		public const int Base_TextAppearance_AppCompat_Large_Inverse = 2131492889;

		public const int Base_TextAppearance_AppCompat_Light_Widget_PopupMenu_Large = 2131492890;

		public const int Base_TextAppearance_AppCompat_Light_Widget_PopupMenu_Small = 2131492891;

		public const int Base_TextAppearance_AppCompat_Medium = 2131492892;

		public const int Base_TextAppearance_AppCompat_Medium_Inverse = 2131492893;

		public const int Base_TextAppearance_AppCompat_Menu = 2131492894;

		public const int Base_TextAppearance_AppCompat_SearchResult = 2131492895;

		public const int Base_TextAppearance_AppCompat_SearchResult_Subtitle = 2131492896;

		public const int Base_TextAppearance_AppCompat_SearchResult_Title = 2131492897;

		public const int Base_TextAppearance_AppCompat_Small = 2131492898;

		public const int Base_TextAppearance_AppCompat_Small_Inverse = 2131492899;

		public const int Base_TextAppearance_AppCompat_Subhead = 2131492900;

		public const int Base_TextAppearance_AppCompat_Subhead_Inverse = 2131492901;

		public const int Base_TextAppearance_AppCompat_Title = 2131492902;

		public const int Base_TextAppearance_AppCompat_Title_Inverse = 2131492903;

		public const int Base_TextAppearance_AppCompat_Tooltip = 2131492904;

		public const int Base_TextAppearance_AppCompat_Widget_ActionBar_Menu = 2131492905;

		public const int Base_TextAppearance_AppCompat_Widget_ActionBar_Subtitle = 2131492906;

		public const int Base_TextAppearance_AppCompat_Widget_ActionBar_Subtitle_Inverse = 2131492907;

		public const int Base_TextAppearance_AppCompat_Widget_ActionBar_Title = 2131492908;

		public const int Base_TextAppearance_AppCompat_Widget_ActionBar_Title_Inverse = 2131492909;

		public const int Base_TextAppearance_AppCompat_Widget_ActionMode_Subtitle = 2131492910;

		public const int Base_TextAppearance_AppCompat_Widget_ActionMode_Title = 2131492911;

		public const int Base_TextAppearance_AppCompat_Widget_Button = 2131492912;

		public const int Base_TextAppearance_AppCompat_Widget_Button_Borderless_Colored = 2131492913;

		public const int Base_TextAppearance_AppCompat_Widget_Button_Colored = 2131492914;

		public const int Base_TextAppearance_AppCompat_Widget_Button_Inverse = 2131492915;

		public const int Base_TextAppearance_AppCompat_Widget_DropDownItem = 2131492916;

		public const int Base_TextAppearance_AppCompat_Widget_PopupMenu_Header = 2131492917;

		public const int Base_TextAppearance_AppCompat_Widget_PopupMenu_Large = 2131492918;

		public const int Base_TextAppearance_AppCompat_Widget_PopupMenu_Small = 2131492919;

		public const int Base_TextAppearance_AppCompat_Widget_Switch = 2131492920;

		public const int Base_TextAppearance_AppCompat_Widget_TextView_SpinnerItem = 2131492921;

		public const int Base_TextAppearance_Widget_AppCompat_ExpandedMenu_Item = 2131492922;

		public const int Base_TextAppearance_Widget_AppCompat_Toolbar_Subtitle = 2131492923;

		public const int Base_TextAppearance_Widget_AppCompat_Toolbar_Title = 2131492924;

		public const int Base_ThemeOverlay_AppCompat = 2131492939;

		public const int Base_ThemeOverlay_AppCompat_ActionBar = 2131492940;

		public const int Base_ThemeOverlay_AppCompat_Dark = 2131492941;

		public const int Base_ThemeOverlay_AppCompat_Dark_ActionBar = 2131492942;

		public const int Base_ThemeOverlay_AppCompat_Dialog = 2131492943;

		public const int Base_ThemeOverlay_AppCompat_Dialog_Alert = 2131492944;

		public const int Base_ThemeOverlay_AppCompat_Light = 2131492945;

		public const int Base_Theme_AppCompat = 2131492925;

		public const int Base_Theme_AppCompat_CompactMenu = 2131492926;

		public const int Base_Theme_AppCompat_Dialog = 2131492927;

		public const int Base_Theme_AppCompat_DialogWhenLarge = 2131492931;

		public const int Base_Theme_AppCompat_Dialog_Alert = 2131492928;

		public const int Base_Theme_AppCompat_Dialog_FixedSize = 2131492929;

		public const int Base_Theme_AppCompat_Dialog_MinWidth = 2131492930;

		public const int Base_Theme_AppCompat_Light = 2131492932;

		public const int Base_Theme_AppCompat_Light_DarkActionBar = 2131492933;

		public const int Base_Theme_AppCompat_Light_Dialog = 2131492934;

		public const int Base_Theme_AppCompat_Light_DialogWhenLarge = 2131492938;

		public const int Base_Theme_AppCompat_Light_Dialog_Alert = 2131492935;

		public const int Base_Theme_AppCompat_Light_Dialog_FixedSize = 2131492936;

		public const int Base_Theme_AppCompat_Light_Dialog_MinWidth = 2131492937;

		public const int Base_V21_ThemeOverlay_AppCompat_Dialog = 2131492950;

		public const int Base_V21_Theme_AppCompat = 2131492946;

		public const int Base_V21_Theme_AppCompat_Dialog = 2131492947;

		public const int Base_V21_Theme_AppCompat_Light = 2131492948;

		public const int Base_V21_Theme_AppCompat_Light_Dialog = 2131492949;

		public const int Base_V22_Theme_AppCompat = 2131492951;

		public const int Base_V22_Theme_AppCompat_Light = 2131492952;

		public const int Base_V23_Theme_AppCompat = 2131492953;

		public const int Base_V23_Theme_AppCompat_Light = 2131492954;

		public const int Base_V26_Theme_AppCompat = 2131492955;

		public const int Base_V26_Theme_AppCompat_Light = 2131492956;

		public const int Base_V26_Widget_AppCompat_Toolbar = 2131492957;

		public const int Base_V28_Theme_AppCompat = 2131492958;

		public const int Base_V28_Theme_AppCompat_Light = 2131492959;

		public const int Base_V7_ThemeOverlay_AppCompat_Dialog = 2131492964;

		public const int Base_V7_Theme_AppCompat = 2131492960;

		public const int Base_V7_Theme_AppCompat_Dialog = 2131492961;

		public const int Base_V7_Theme_AppCompat_Light = 2131492962;

		public const int Base_V7_Theme_AppCompat_Light_Dialog = 2131492963;

		public const int Base_V7_Widget_AppCompat_AutoCompleteTextView = 2131492965;

		public const int Base_V7_Widget_AppCompat_EditText = 2131492966;

		public const int Base_V7_Widget_AppCompat_Toolbar = 2131492967;

		public const int Base_Widget_AppCompat_ActionBar = 2131492968;

		public const int Base_Widget_AppCompat_ActionBar_Solid = 2131492969;

		public const int Base_Widget_AppCompat_ActionBar_TabBar = 2131492970;

		public const int Base_Widget_AppCompat_ActionBar_TabText = 2131492971;

		public const int Base_Widget_AppCompat_ActionBar_TabView = 2131492972;

		public const int Base_Widget_AppCompat_ActionButton = 2131492973;

		public const int Base_Widget_AppCompat_ActionButton_CloseMode = 2131492974;

		public const int Base_Widget_AppCompat_ActionButton_Overflow = 2131492975;

		public const int Base_Widget_AppCompat_ActionMode = 2131492976;

		public const int Base_Widget_AppCompat_ActivityChooserView = 2131492977;

		public const int Base_Widget_AppCompat_AutoCompleteTextView = 2131492978;

		public const int Base_Widget_AppCompat_Button = 2131492979;

		public const int Base_Widget_AppCompat_ButtonBar = 2131492985;

		public const int Base_Widget_AppCompat_ButtonBar_AlertDialog = 2131492986;

		public const int Base_Widget_AppCompat_Button_Borderless = 2131492980;

		public const int Base_Widget_AppCompat_Button_Borderless_Colored = 2131492981;

		public const int Base_Widget_AppCompat_Button_ButtonBar_AlertDialog = 2131492982;

		public const int Base_Widget_AppCompat_Button_Colored = 2131492983;

		public const int Base_Widget_AppCompat_Button_Small = 2131492984;

		public const int Base_Widget_AppCompat_CompoundButton_CheckBox = 2131492987;

		public const int Base_Widget_AppCompat_CompoundButton_RadioButton = 2131492988;

		public const int Base_Widget_AppCompat_CompoundButton_Switch = 2131492989;

		public const int Base_Widget_AppCompat_DrawerArrowToggle = 2131492990;

		public const int Base_Widget_AppCompat_DrawerArrowToggle_Common = 2131492991;

		public const int Base_Widget_AppCompat_DropDownItem_Spinner = 2131492992;

		public const int Base_Widget_AppCompat_EditText = 2131492993;

		public const int Base_Widget_AppCompat_ImageButton = 2131492994;

		public const int Base_Widget_AppCompat_Light_ActionBar = 2131492995;

		public const int Base_Widget_AppCompat_Light_ActionBar_Solid = 2131492996;

		public const int Base_Widget_AppCompat_Light_ActionBar_TabBar = 2131492997;

		public const int Base_Widget_AppCompat_Light_ActionBar_TabText = 2131492998;

		public const int Base_Widget_AppCompat_Light_ActionBar_TabText_Inverse = 2131492999;

		public const int Base_Widget_AppCompat_Light_ActionBar_TabView = 2131493000;

		public const int Base_Widget_AppCompat_Light_PopupMenu = 2131493001;

		public const int Base_Widget_AppCompat_Light_PopupMenu_Overflow = 2131493002;

		public const int Base_Widget_AppCompat_ListMenuView = 2131493003;

		public const int Base_Widget_AppCompat_ListPopupWindow = 2131493004;

		public const int Base_Widget_AppCompat_ListView = 2131493005;

		public const int Base_Widget_AppCompat_ListView_DropDown = 2131493006;

		public const int Base_Widget_AppCompat_ListView_Menu = 2131493007;

		public const int Base_Widget_AppCompat_PopupMenu = 2131493008;

		public const int Base_Widget_AppCompat_PopupMenu_Overflow = 2131493009;

		public const int Base_Widget_AppCompat_PopupWindow = 2131493010;

		public const int Base_Widget_AppCompat_ProgressBar = 2131493011;

		public const int Base_Widget_AppCompat_ProgressBar_Horizontal = 2131493012;

		public const int Base_Widget_AppCompat_RatingBar = 2131493013;

		public const int Base_Widget_AppCompat_RatingBar_Indicator = 2131493014;

		public const int Base_Widget_AppCompat_RatingBar_Small = 2131493015;

		public const int Base_Widget_AppCompat_SearchView = 2131493016;

		public const int Base_Widget_AppCompat_SearchView_ActionBar = 2131493017;

		public const int Base_Widget_AppCompat_SeekBar = 2131493018;

		public const int Base_Widget_AppCompat_SeekBar_Discrete = 2131493019;

		public const int Base_Widget_AppCompat_Spinner = 2131493020;

		public const int Base_Widget_AppCompat_Spinner_Underlined = 2131493021;

		public const int Base_Widget_AppCompat_TextView_SpinnerItem = 2131493022;

		public const int Base_Widget_AppCompat_Toolbar = 2131493023;

		public const int Base_Widget_AppCompat_Toolbar_Button_Navigation = 2131493024;

		public const int CardView = 2131493025;

		public const int CardView_Dark = 2131493026;

		public const int CardView_Light = 2131493027;

		public const int com_facebook_activity_theme = 2131493245;

		public const int com_facebook_auth_dialog = 2131493246;

		public const int com_facebook_auth_dialog_instructions_textview = 2131493247;

		public const int com_facebook_button = 2131493248;

		public const int com_facebook_button_like = 2131493249;

		public const int com_facebook_button_send = 2131493250;

		public const int com_facebook_button_share = 2131493251;

		public const int com_facebook_loginview_default_style = 2131493252;

		public const int ExoMediaButton = 2131493028;

		public const int ExoMediaButton_FastForward = 2131493029;

		public const int ExoMediaButton_Next = 2131493030;

		public const int ExoMediaButton_Pause = 2131493031;

		public const int ExoMediaButton_Play = 2131493032;

		public const int ExoMediaButton_Previous = 2131493033;

		public const int ExoMediaButton_Rewind = 2131493034;

		public const int ExoMediaButton_Shuffle = 2131493035;

		public const int HockeyApp_ButtonStyle = 2131493036;

		public const int HockeyApp_EditTextStyle = 2131493037;

		public const int HockeyApp_SingleLineInputStyle = 2131493038;

		public const int MessengerButton = 2131493039;

		public const int MessengerButtonText = 2131493046;

		public const int MessengerButtonText_Blue = 2131493047;

		public const int MessengerButtonText_Blue_Large = 2131493048;

		public const int MessengerButtonText_Blue_Small = 2131493049;

		public const int MessengerButtonText_White = 2131493050;

		public const int MessengerButtonText_White_Large = 2131493051;

		public const int MessengerButtonText_White_Small = 2131493052;

		public const int MessengerButton_Blue = 2131493040;

		public const int MessengerButton_Blue_Large = 2131493041;

		public const int MessengerButton_Blue_Small = 2131493042;

		public const int MessengerButton_White = 2131493043;

		public const int MessengerButton_White_Large = 2131493044;

		public const int MessengerButton_White_Small = 2131493045;

		public const int Platform_AppCompat = 2131493053;

		public const int Platform_AppCompat_Light = 2131493054;

		public const int Platform_ThemeOverlay_AppCompat = 2131493055;

		public const int Platform_ThemeOverlay_AppCompat_Dark = 2131493056;

		public const int Platform_ThemeOverlay_AppCompat_Light = 2131493057;

		public const int Platform_V21_AppCompat = 2131493058;

		public const int Platform_V21_AppCompat_Light = 2131493059;

		public const int Platform_V25_AppCompat = 2131493060;

		public const int Platform_V25_AppCompat_Light = 2131493061;

		public const int Platform_Widget_AppCompat_Spinner = 2131493062;

		public const int RtlOverlay_DialogWindowTitle_AppCompat = 2131493063;

		public const int RtlOverlay_Widget_AppCompat_ActionBar_TitleItem = 2131493064;

		public const int RtlOverlay_Widget_AppCompat_DialogTitle_Icon = 2131493065;

		public const int RtlOverlay_Widget_AppCompat_PopupMenuItem = 2131493066;

		public const int RtlOverlay_Widget_AppCompat_PopupMenuItem_InternalGroup = 2131493067;

		public const int RtlOverlay_Widget_AppCompat_PopupMenuItem_Shortcut = 2131493068;

		public const int RtlOverlay_Widget_AppCompat_PopupMenuItem_SubmenuArrow = 2131493069;

		public const int RtlOverlay_Widget_AppCompat_PopupMenuItem_Text = 2131493070;

		public const int RtlOverlay_Widget_AppCompat_PopupMenuItem_Title = 2131493071;

		public const int RtlOverlay_Widget_AppCompat_SearchView_MagIcon = 2131493077;

		public const int RtlOverlay_Widget_AppCompat_Search_DropDown = 2131493072;

		public const int RtlOverlay_Widget_AppCompat_Search_DropDown_Icon1 = 2131493073;

		public const int RtlOverlay_Widget_AppCompat_Search_DropDown_Icon2 = 2131493074;

		public const int RtlOverlay_Widget_AppCompat_Search_DropDown_Query = 2131493075;

		public const int RtlOverlay_Widget_AppCompat_Search_DropDown_Text = 2131493076;

		public const int RtlUnderlay_Widget_AppCompat_ActionButton = 2131493078;

		public const int RtlUnderlay_Widget_AppCompat_ActionButton_Overflow = 2131493079;

		public const int TextAppearance_AppCompat = 2131493080;

		public const int TextAppearance_AppCompat_Body1 = 2131493081;

		public const int TextAppearance_AppCompat_Body2 = 2131493082;

		public const int TextAppearance_AppCompat_Button = 2131493083;

		public const int TextAppearance_AppCompat_Caption = 2131493084;

		public const int TextAppearance_AppCompat_Display1 = 2131493085;

		public const int TextAppearance_AppCompat_Display2 = 2131493086;

		public const int TextAppearance_AppCompat_Display3 = 2131493087;

		public const int TextAppearance_AppCompat_Display4 = 2131493088;

		public const int TextAppearance_AppCompat_Headline = 2131493089;

		public const int TextAppearance_AppCompat_Inverse = 2131493090;

		public const int TextAppearance_AppCompat_Large = 2131493091;

		public const int TextAppearance_AppCompat_Large_Inverse = 2131493092;

		public const int TextAppearance_AppCompat_Light_SearchResult_Subtitle = 2131493093;

		public const int TextAppearance_AppCompat_Light_SearchResult_Title = 2131493094;

		public const int TextAppearance_AppCompat_Light_Widget_PopupMenu_Large = 2131493095;

		public const int TextAppearance_AppCompat_Light_Widget_PopupMenu_Small = 2131493096;

		public const int TextAppearance_AppCompat_Medium = 2131493097;

		public const int TextAppearance_AppCompat_Medium_Inverse = 2131493098;

		public const int TextAppearance_AppCompat_Menu = 2131493099;

		public const int TextAppearance_AppCompat_SearchResult_Subtitle = 2131493100;

		public const int TextAppearance_AppCompat_SearchResult_Title = 2131493101;

		public const int TextAppearance_AppCompat_Small = 2131493102;

		public const int TextAppearance_AppCompat_Small_Inverse = 2131493103;

		public const int TextAppearance_AppCompat_Subhead = 2131493104;

		public const int TextAppearance_AppCompat_Subhead_Inverse = 2131493105;

		public const int TextAppearance_AppCompat_Title = 2131493106;

		public const int TextAppearance_AppCompat_Title_Inverse = 2131493107;

		public const int TextAppearance_AppCompat_Tooltip = 2131493108;

		public const int TextAppearance_AppCompat_Widget_ActionBar_Menu = 2131493109;

		public const int TextAppearance_AppCompat_Widget_ActionBar_Subtitle = 2131493110;

		public const int TextAppearance_AppCompat_Widget_ActionBar_Subtitle_Inverse = 2131493111;

		public const int TextAppearance_AppCompat_Widget_ActionBar_Title = 2131493112;

		public const int TextAppearance_AppCompat_Widget_ActionBar_Title_Inverse = 2131493113;

		public const int TextAppearance_AppCompat_Widget_ActionMode_Subtitle = 2131493114;

		public const int TextAppearance_AppCompat_Widget_ActionMode_Subtitle_Inverse = 2131493115;

		public const int TextAppearance_AppCompat_Widget_ActionMode_Title = 2131493116;

		public const int TextAppearance_AppCompat_Widget_ActionMode_Title_Inverse = 2131493117;

		public const int TextAppearance_AppCompat_Widget_Button = 2131493118;

		public const int TextAppearance_AppCompat_Widget_Button_Borderless_Colored = 2131493119;

		public const int TextAppearance_AppCompat_Widget_Button_Colored = 2131493120;

		public const int TextAppearance_AppCompat_Widget_Button_Inverse = 2131493121;

		public const int TextAppearance_AppCompat_Widget_DropDownItem = 2131493122;

		public const int TextAppearance_AppCompat_Widget_PopupMenu_Header = 2131493123;

		public const int TextAppearance_AppCompat_Widget_PopupMenu_Large = 2131493124;

		public const int TextAppearance_AppCompat_Widget_PopupMenu_Small = 2131493125;

		public const int TextAppearance_AppCompat_Widget_Switch = 2131493126;

		public const int TextAppearance_AppCompat_Widget_TextView_SpinnerItem = 2131493127;

		public const int TextAppearance_Compat_Notification = 2131493128;

		public const int TextAppearance_Compat_Notification_Info = 2131493129;

		public const int TextAppearance_Compat_Notification_Info_Media = 2131493130;

		public const int TextAppearance_Compat_Notification_Line2 = 2131493131;

		public const int TextAppearance_Compat_Notification_Line2_Media = 2131493132;

		public const int TextAppearance_Compat_Notification_Media = 2131493133;

		public const int TextAppearance_Compat_Notification_Time = 2131493134;

		public const int TextAppearance_Compat_Notification_Time_Media = 2131493135;

		public const int TextAppearance_Compat_Notification_Title = 2131493136;

		public const int TextAppearance_Compat_Notification_Title_Media = 2131493137;

		public const int TextAppearance_Widget_AppCompat_ExpandedMenu_Item = 2131493138;

		public const int TextAppearance_Widget_AppCompat_Toolbar_Subtitle = 2131493139;

		public const int TextAppearance_Widget_AppCompat_Toolbar_Title = 2131493140;

		public const int ThemeOverlay_AppCompat = 2131493163;

		public const int ThemeOverlay_AppCompat_ActionBar = 2131493164;

		public const int ThemeOverlay_AppCompat_Dark = 2131493165;

		public const int ThemeOverlay_AppCompat_Dark_ActionBar = 2131493166;

		public const int ThemeOverlay_AppCompat_Dialog = 2131493167;

		public const int ThemeOverlay_AppCompat_Dialog_Alert = 2131493168;

		public const int ThemeOverlay_AppCompat_Light = 2131493169;

		public const int Theme_AppCompat = 2131493141;

		public const int Theme_AppCompat_CompactMenu = 2131493142;

		public const int Theme_AppCompat_DayNight = 2131493143;

		public const int Theme_AppCompat_DayNight_DarkActionBar = 2131493144;

		public const int Theme_AppCompat_DayNight_Dialog = 2131493145;

		public const int Theme_AppCompat_DayNight_DialogWhenLarge = 2131493148;

		public const int Theme_AppCompat_DayNight_Dialog_Alert = 2131493146;

		public const int Theme_AppCompat_DayNight_Dialog_MinWidth = 2131493147;

		public const int Theme_AppCompat_DayNight_NoActionBar = 2131493149;

		public const int Theme_AppCompat_Dialog = 2131493150;

		public const int Theme_AppCompat_DialogWhenLarge = 2131493153;

		public const int Theme_AppCompat_Dialog_Alert = 2131493151;

		public const int Theme_AppCompat_Dialog_MinWidth = 2131493152;

		public const int Theme_AppCompat_Light = 2131493154;

		public const int Theme_AppCompat_Light_DarkActionBar = 2131493155;

		public const int Theme_AppCompat_Light_Dialog = 2131493156;

		public const int Theme_AppCompat_Light_DialogWhenLarge = 2131493159;

		public const int Theme_AppCompat_Light_Dialog_Alert = 2131493157;

		public const int Theme_AppCompat_Light_Dialog_MinWidth = 2131493158;

		public const int Theme_AppCompat_Light_NoActionBar = 2131493160;

		public const int Theme_AppCompat_NoActionBar = 2131493161;

		public const int Theme_IAPTheme = 2131493162;

		public const int tooltip_bubble_text = 2131493253;

		public const int Widget_AppCompat_ActionBar = 2131493170;

		public const int Widget_AppCompat_ActionBar_Solid = 2131493171;

		public const int Widget_AppCompat_ActionBar_TabBar = 2131493172;

		public const int Widget_AppCompat_ActionBar_TabText = 2131493173;

		public const int Widget_AppCompat_ActionBar_TabView = 2131493174;

		public const int Widget_AppCompat_ActionButton = 2131493175;

		public const int Widget_AppCompat_ActionButton_CloseMode = 2131493176;

		public const int Widget_AppCompat_ActionButton_Overflow = 2131493177;

		public const int Widget_AppCompat_ActionMode = 2131493178;

		public const int Widget_AppCompat_ActivityChooserView = 2131493179;

		public const int Widget_AppCompat_AutoCompleteTextView = 2131493180;

		public const int Widget_AppCompat_Button = 2131493181;

		public const int Widget_AppCompat_ButtonBar = 2131493187;

		public const int Widget_AppCompat_ButtonBar_AlertDialog = 2131493188;

		public const int Widget_AppCompat_Button_Borderless = 2131493182;

		public const int Widget_AppCompat_Button_Borderless_Colored = 2131493183;

		public const int Widget_AppCompat_Button_ButtonBar_AlertDialog = 2131493184;

		public const int Widget_AppCompat_Button_Colored = 2131493185;

		public const int Widget_AppCompat_Button_Small = 2131493186;

		public const int Widget_AppCompat_CompoundButton_CheckBox = 2131493189;

		public const int Widget_AppCompat_CompoundButton_RadioButton = 2131493190;

		public const int Widget_AppCompat_CompoundButton_Switch = 2131493191;

		public const int Widget_AppCompat_DrawerArrowToggle = 2131493192;

		public const int Widget_AppCompat_DropDownItem_Spinner = 2131493193;

		public const int Widget_AppCompat_EditText = 2131493194;

		public const int Widget_AppCompat_ImageButton = 2131493195;

		public const int Widget_AppCompat_Light_ActionBar = 2131493196;

		public const int Widget_AppCompat_Light_ActionBar_Solid = 2131493197;

		public const int Widget_AppCompat_Light_ActionBar_Solid_Inverse = 2131493198;

		public const int Widget_AppCompat_Light_ActionBar_TabBar = 2131493199;

		public const int Widget_AppCompat_Light_ActionBar_TabBar_Inverse = 2131493200;

		public const int Widget_AppCompat_Light_ActionBar_TabText = 2131493201;

		public const int Widget_AppCompat_Light_ActionBar_TabText_Inverse = 2131493202;

		public const int Widget_AppCompat_Light_ActionBar_TabView = 2131493203;

		public const int Widget_AppCompat_Light_ActionBar_TabView_Inverse = 2131493204;

		public const int Widget_AppCompat_Light_ActionButton = 2131493205;

		public const int Widget_AppCompat_Light_ActionButton_CloseMode = 2131493206;

		public const int Widget_AppCompat_Light_ActionButton_Overflow = 2131493207;

		public const int Widget_AppCompat_Light_ActionMode_Inverse = 2131493208;

		public const int Widget_AppCompat_Light_ActivityChooserView = 2131493209;

		public const int Widget_AppCompat_Light_AutoCompleteTextView = 2131493210;

		public const int Widget_AppCompat_Light_DropDownItem_Spinner = 2131493211;

		public const int Widget_AppCompat_Light_ListPopupWindow = 2131493212;

		public const int Widget_AppCompat_Light_ListView_DropDown = 2131493213;

		public const int Widget_AppCompat_Light_PopupMenu = 2131493214;

		public const int Widget_AppCompat_Light_PopupMenu_Overflow = 2131493215;

		public const int Widget_AppCompat_Light_SearchView = 2131493216;

		public const int Widget_AppCompat_Light_Spinner_DropDown_ActionBar = 2131493217;

		public const int Widget_AppCompat_ListMenuView = 2131493218;

		public const int Widget_AppCompat_ListPopupWindow = 2131493219;

		public const int Widget_AppCompat_ListView = 2131493220;

		public const int Widget_AppCompat_ListView_DropDown = 2131493221;

		public const int Widget_AppCompat_ListView_Menu = 2131493222;

		public const int Widget_AppCompat_PopupMenu = 2131493223;

		public const int Widget_AppCompat_PopupMenu_Overflow = 2131493224;

		public const int Widget_AppCompat_PopupWindow = 2131493225;

		public const int Widget_AppCompat_ProgressBar = 2131493226;

		public const int Widget_AppCompat_ProgressBar_Horizontal = 2131493227;

		public const int Widget_AppCompat_RatingBar = 2131493228;

		public const int Widget_AppCompat_RatingBar_Indicator = 2131493229;

		public const int Widget_AppCompat_RatingBar_Small = 2131493230;

		public const int Widget_AppCompat_SearchView = 2131493231;

		public const int Widget_AppCompat_SearchView_ActionBar = 2131493232;

		public const int Widget_AppCompat_SeekBar = 2131493233;

		public const int Widget_AppCompat_SeekBar_Discrete = 2131493234;

		public const int Widget_AppCompat_Spinner = 2131493235;

		public const int Widget_AppCompat_Spinner_DropDown = 2131493236;

		public const int Widget_AppCompat_Spinner_DropDown_ActionBar = 2131493237;

		public const int Widget_AppCompat_Spinner_Underlined = 2131493238;

		public const int Widget_AppCompat_TextView_SpinnerItem = 2131493239;

		public const int Widget_AppCompat_Toolbar = 2131493240;

		public const int Widget_AppCompat_Toolbar_Button_Navigation = 2131493241;

		public const int Widget_Compat_NotificationActionContainer = 2131493242;

		public const int Widget_Compat_NotificationActionText = 2131493243;

		public const int Widget_Support_CoordinatorLayout = 2131493244;

		static Style()
		{
			ResourceIdManager.UpdateIdValues();
		}

		private Style()
		{
		}
	}

	public class Styleable
	{
		public static int[] ActionBar;

		public static int[] ActionBarLayout;

		public const int ActionBarLayout_android_layout_gravity = 0;

		public const int ActionBar_background = 0;

		public const int ActionBar_backgroundSplit = 1;

		public const int ActionBar_backgroundStacked = 2;

		public const int ActionBar_contentInsetEnd = 3;

		public const int ActionBar_contentInsetEndWithActions = 4;

		public const int ActionBar_contentInsetLeft = 5;

		public const int ActionBar_contentInsetRight = 6;

		public const int ActionBar_contentInsetStart = 7;

		public const int ActionBar_contentInsetStartWithNavigation = 8;

		public const int ActionBar_customNavigationLayout = 9;

		public const int ActionBar_displayOptions = 10;

		public const int ActionBar_divider = 11;

		public const int ActionBar_elevation = 12;

		public const int ActionBar_height = 13;

		public const int ActionBar_hideOnContentScroll = 14;

		public const int ActionBar_homeAsUpIndicator = 15;

		public const int ActionBar_homeLayout = 16;

		public const int ActionBar_icon = 17;

		public const int ActionBar_indeterminateProgressStyle = 18;

		public const int ActionBar_itemPadding = 19;

		public const int ActionBar_logo = 20;

		public const int ActionBar_navigationMode = 21;

		public const int ActionBar_popupTheme = 22;

		public const int ActionBar_progressBarPadding = 23;

		public const int ActionBar_progressBarStyle = 24;

		public const int ActionBar_subtitle = 25;

		public const int ActionBar_subtitleTextStyle = 26;

		public const int ActionBar_title = 27;

		public const int ActionBar_titleTextStyle = 28;

		public static int[] ActionMenuItemView;

		public const int ActionMenuItemView_android_minWidth = 0;

		public static int[] ActionMenuView;

		public static int[] ActionMode;

		public const int ActionMode_background = 0;

		public const int ActionMode_backgroundSplit = 1;

		public const int ActionMode_closeItemLayout = 2;

		public const int ActionMode_height = 3;

		public const int ActionMode_subtitleTextStyle = 4;

		public const int ActionMode_titleTextStyle = 5;

		public static int[] ActivityChooserView;

		public const int ActivityChooserView_expandActivityOverflowButtonDrawable = 0;

		public const int ActivityChooserView_initialActivityCount = 1;

		public static int[] AdsAttrs;

		public const int AdsAttrs_adSize = 0;

		public const int AdsAttrs_adSizes = 1;

		public const int AdsAttrs_adUnitId = 2;

		public static int[] AlertDialog;

		public const int AlertDialog_android_layout = 0;

		public const int AlertDialog_buttonIconDimen = 1;

		public const int AlertDialog_buttonPanelSideLayout = 2;

		public const int AlertDialog_listItemLayout = 3;

		public const int AlertDialog_listLayout = 4;

		public const int AlertDialog_multiChoiceItemLayout = 5;

		public const int AlertDialog_showTitle = 6;

		public const int AlertDialog_singleChoiceItemLayout = 7;

		public static int[] AnimatedStateListDrawableCompat;

		public const int AnimatedStateListDrawableCompat_android_constantSize = 3;

		public const int AnimatedStateListDrawableCompat_android_dither = 0;

		public const int AnimatedStateListDrawableCompat_android_enterFadeDuration = 4;

		public const int AnimatedStateListDrawableCompat_android_exitFadeDuration = 5;

		public const int AnimatedStateListDrawableCompat_android_variablePadding = 2;

		public const int AnimatedStateListDrawableCompat_android_visible = 1;

		public static int[] AnimatedStateListDrawableItem;

		public const int AnimatedStateListDrawableItem_android_drawable = 1;

		public const int AnimatedStateListDrawableItem_android_id = 0;

		public static int[] AnimatedStateListDrawableTransition;

		public const int AnimatedStateListDrawableTransition_android_drawable = 0;

		public const int AnimatedStateListDrawableTransition_android_fromId = 2;

		public const int AnimatedStateListDrawableTransition_android_reversible = 3;

		public const int AnimatedStateListDrawableTransition_android_toId = 1;

		public static int[] AppCompatImageView;

		public const int AppCompatImageView_android_src = 0;

		public const int AppCompatImageView_srcCompat = 1;

		public const int AppCompatImageView_tint = 2;

		public const int AppCompatImageView_tintMode = 3;

		public static int[] AppCompatSeekBar;

		public const int AppCompatSeekBar_android_thumb = 0;

		public const int AppCompatSeekBar_tickMark = 1;

		public const int AppCompatSeekBar_tickMarkTint = 2;

		public const int AppCompatSeekBar_tickMarkTintMode = 3;

		public static int[] AppCompatTextHelper;

		public const int AppCompatTextHelper_android_drawableBottom = 2;

		public const int AppCompatTextHelper_android_drawableEnd = 6;

		public const int AppCompatTextHelper_android_drawableLeft = 3;

		public const int AppCompatTextHelper_android_drawableRight = 4;

		public const int AppCompatTextHelper_android_drawableStart = 5;

		public const int AppCompatTextHelper_android_drawableTop = 1;

		public const int AppCompatTextHelper_android_textAppearance = 0;

		public static int[] AppCompatTextView;

		public const int AppCompatTextView_android_textAppearance = 0;

		public const int AppCompatTextView_autoSizeMaxTextSize = 1;

		public const int AppCompatTextView_autoSizeMinTextSize = 2;

		public const int AppCompatTextView_autoSizePresetSizes = 3;

		public const int AppCompatTextView_autoSizeStepGranularity = 4;

		public const int AppCompatTextView_autoSizeTextType = 5;

		public const int AppCompatTextView_firstBaselineToTopHeight = 6;

		public const int AppCompatTextView_fontFamily = 7;

		public const int AppCompatTextView_lastBaselineToBottomHeight = 8;

		public const int AppCompatTextView_lineHeight = 9;

		public const int AppCompatTextView_textAllCaps = 10;

		public static int[] AppCompatTheme;

		public const int AppCompatTheme_actionBarDivider = 2;

		public const int AppCompatTheme_actionBarItemBackground = 3;

		public const int AppCompatTheme_actionBarPopupTheme = 4;

		public const int AppCompatTheme_actionBarSize = 5;

		public const int AppCompatTheme_actionBarSplitStyle = 6;

		public const int AppCompatTheme_actionBarStyle = 7;

		public const int AppCompatTheme_actionBarTabBarStyle = 8;

		public const int AppCompatTheme_actionBarTabStyle = 9;

		public const int AppCompatTheme_actionBarTabTextStyle = 10;

		public const int AppCompatTheme_actionBarTheme = 11;

		public const int AppCompatTheme_actionBarWidgetTheme = 12;

		public const int AppCompatTheme_actionButtonStyle = 13;

		public const int AppCompatTheme_actionDropDownStyle = 14;

		public const int AppCompatTheme_actionMenuTextAppearance = 15;

		public const int AppCompatTheme_actionMenuTextColor = 16;

		public const int AppCompatTheme_actionModeBackground = 17;

		public const int AppCompatTheme_actionModeCloseButtonStyle = 18;

		public const int AppCompatTheme_actionModeCloseDrawable = 19;

		public const int AppCompatTheme_actionModeCopyDrawable = 20;

		public const int AppCompatTheme_actionModeCutDrawable = 21;

		public const int AppCompatTheme_actionModeFindDrawable = 22;

		public const int AppCompatTheme_actionModePasteDrawable = 23;

		public const int AppCompatTheme_actionModePopupWindowStyle = 24;

		public const int AppCompatTheme_actionModeSelectAllDrawable = 25;

		public const int AppCompatTheme_actionModeShareDrawable = 26;

		public const int AppCompatTheme_actionModeSplitBackground = 27;

		public const int AppCompatTheme_actionModeStyle = 28;

		public const int AppCompatTheme_actionModeWebSearchDrawable = 29;

		public const int AppCompatTheme_actionOverflowButtonStyle = 30;

		public const int AppCompatTheme_actionOverflowMenuStyle = 31;

		public const int AppCompatTheme_activityChooserViewStyle = 32;

		public const int AppCompatTheme_alertDialogButtonGroupStyle = 33;

		public const int AppCompatTheme_alertDialogCenterButtons = 34;

		public const int AppCompatTheme_alertDialogStyle = 35;

		public const int AppCompatTheme_alertDialogTheme = 36;

		public const int AppCompatTheme_android_windowAnimationStyle = 1;

		public const int AppCompatTheme_android_windowIsFloating = 0;

		public const int AppCompatTheme_autoCompleteTextViewStyle = 37;

		public const int AppCompatTheme_borderlessButtonStyle = 38;

		public const int AppCompatTheme_buttonBarButtonStyle = 39;

		public const int AppCompatTheme_buttonBarNegativeButtonStyle = 40;

		public const int AppCompatTheme_buttonBarNeutralButtonStyle = 41;

		public const int AppCompatTheme_buttonBarPositiveButtonStyle = 42;

		public const int AppCompatTheme_buttonBarStyle = 43;

		public const int AppCompatTheme_buttonStyle = 44;

		public const int AppCompatTheme_buttonStyleSmall = 45;

		public const int AppCompatTheme_checkboxStyle = 46;

		public const int AppCompatTheme_checkedTextViewStyle = 47;

		public const int AppCompatTheme_colorAccent = 48;

		public const int AppCompatTheme_colorBackgroundFloating = 49;

		public const int AppCompatTheme_colorButtonNormal = 50;

		public const int AppCompatTheme_colorControlActivated = 51;

		public const int AppCompatTheme_colorControlHighlight = 52;

		public const int AppCompatTheme_colorControlNormal = 53;

		public const int AppCompatTheme_colorError = 54;

		public const int AppCompatTheme_colorPrimary = 55;

		public const int AppCompatTheme_colorPrimaryDark = 56;

		public const int AppCompatTheme_colorSwitchThumbNormal = 57;

		public const int AppCompatTheme_controlBackground = 58;

		public const int AppCompatTheme_dialogCornerRadius = 59;

		public const int AppCompatTheme_dialogPreferredPadding = 60;

		public const int AppCompatTheme_dialogTheme = 61;

		public const int AppCompatTheme_dividerHorizontal = 62;

		public const int AppCompatTheme_dividerVertical = 63;

		public const int AppCompatTheme_dropdownListPreferredItemHeight = 65;

		public const int AppCompatTheme_dropDownListViewStyle = 64;

		public const int AppCompatTheme_editTextBackground = 66;

		public const int AppCompatTheme_editTextColor = 67;

		public const int AppCompatTheme_editTextStyle = 68;

		public const int AppCompatTheme_homeAsUpIndicator = 69;

		public const int AppCompatTheme_imageButtonStyle = 70;

		public const int AppCompatTheme_listChoiceBackgroundIndicator = 71;

		public const int AppCompatTheme_listDividerAlertDialog = 72;

		public const int AppCompatTheme_listMenuViewStyle = 73;

		public const int AppCompatTheme_listPopupWindowStyle = 74;

		public const int AppCompatTheme_listPreferredItemHeight = 75;

		public const int AppCompatTheme_listPreferredItemHeightLarge = 76;

		public const int AppCompatTheme_listPreferredItemHeightSmall = 77;

		public const int AppCompatTheme_listPreferredItemPaddingLeft = 78;

		public const int AppCompatTheme_listPreferredItemPaddingRight = 79;

		public const int AppCompatTheme_panelBackground = 80;

		public const int AppCompatTheme_panelMenuListTheme = 81;

		public const int AppCompatTheme_panelMenuListWidth = 82;

		public const int AppCompatTheme_popupMenuStyle = 83;

		public const int AppCompatTheme_popupWindowStyle = 84;

		public const int AppCompatTheme_radioButtonStyle = 85;

		public const int AppCompatTheme_ratingBarStyle = 86;

		public const int AppCompatTheme_ratingBarStyleIndicator = 87;

		public const int AppCompatTheme_ratingBarStyleSmall = 88;

		public const int AppCompatTheme_searchViewStyle = 89;

		public const int AppCompatTheme_seekBarStyle = 90;

		public const int AppCompatTheme_selectableItemBackground = 91;

		public const int AppCompatTheme_selectableItemBackgroundBorderless = 92;

		public const int AppCompatTheme_spinnerDropDownItemStyle = 93;

		public const int AppCompatTheme_spinnerStyle = 94;

		public const int AppCompatTheme_switchStyle = 95;

		public const int AppCompatTheme_textAppearanceLargePopupMenu = 96;

		public const int AppCompatTheme_textAppearanceListItem = 97;

		public const int AppCompatTheme_textAppearanceListItemSecondary = 98;

		public const int AppCompatTheme_textAppearanceListItemSmall = 99;

		public const int AppCompatTheme_textAppearancePopupMenuHeader = 100;

		public const int AppCompatTheme_textAppearanceSearchResultSubtitle = 101;

		public const int AppCompatTheme_textAppearanceSearchResultTitle = 102;

		public const int AppCompatTheme_textAppearanceSmallPopupMenu = 103;

		public const int AppCompatTheme_textColorAlertDialogListItem = 104;

		public const int AppCompatTheme_textColorSearchUrl = 105;

		public const int AppCompatTheme_toolbarNavigationButtonStyle = 106;

		public const int AppCompatTheme_toolbarStyle = 107;

		public const int AppCompatTheme_tooltipForegroundColor = 108;

		public const int AppCompatTheme_tooltipFrameBackground = 109;

		public const int AppCompatTheme_viewInflaterClass = 110;

		public const int AppCompatTheme_windowActionBar = 111;

		public const int AppCompatTheme_windowActionBarOverlay = 112;

		public const int AppCompatTheme_windowActionModeOverlay = 113;

		public const int AppCompatTheme_windowFixedHeightMajor = 114;

		public const int AppCompatTheme_windowFixedHeightMinor = 115;

		public const int AppCompatTheme_windowFixedWidthMajor = 116;

		public const int AppCompatTheme_windowFixedWidthMinor = 117;

		public const int AppCompatTheme_windowMinWidthMajor = 118;

		public const int AppCompatTheme_windowMinWidthMinor = 119;

		public const int AppCompatTheme_windowNoTitle = 120;

		public static int[] AspectRatioFrameLayout;

		public const int AspectRatioFrameLayout_resize_mode = 0;

		public static int[] ButtonBarLayout;

		public const int ButtonBarLayout_allowStacking = 0;

		public static int[] CardView;

		public const int CardView_android_minHeight = 1;

		public const int CardView_android_minWidth = 0;

		public const int CardView_cardBackgroundColor = 2;

		public const int CardView_cardCornerRadius = 3;

		public const int CardView_cardElevation = 4;

		public const int CardView_cardMaxElevation = 5;

		public const int CardView_cardPreventCornerOverlap = 6;

		public const int CardView_cardUseCompatPadding = 7;

		public const int CardView_contentPadding = 8;

		public const int CardView_contentPaddingBottom = 9;

		public const int CardView_contentPaddingLeft = 10;

		public const int CardView_contentPaddingRight = 11;

		public const int CardView_contentPaddingTop = 12;

		public static int[] ColorStateListItem;

		public const int ColorStateListItem_alpha = 2;

		public const int ColorStateListItem_android_alpha = 1;

		public const int ColorStateListItem_android_color = 0;

		public static int[] CompoundButton;

		public const int CompoundButton_android_button = 0;

		public const int CompoundButton_buttonTint = 1;

		public const int CompoundButton_buttonTintMode = 2;

		public static int[] com_facebook_like_view;

		public const int com_facebook_like_view_com_facebook_auxiliary_view_position = 0;

		public const int com_facebook_like_view_com_facebook_foreground_color = 1;

		public const int com_facebook_like_view_com_facebook_horizontal_alignment = 2;

		public const int com_facebook_like_view_com_facebook_object_id = 3;

		public const int com_facebook_like_view_com_facebook_object_type = 4;

		public const int com_facebook_like_view_com_facebook_style = 5;

		public static int[] com_facebook_login_view;

		public const int com_facebook_login_view_com_facebook_confirm_logout = 0;

		public const int com_facebook_login_view_com_facebook_login_text = 1;

		public const int com_facebook_login_view_com_facebook_logout_text = 2;

		public const int com_facebook_login_view_com_facebook_tooltip_mode = 3;

		public static int[] com_facebook_profile_picture_view;

		public const int com_facebook_profile_picture_view_com_facebook_is_cropped = 0;

		public const int com_facebook_profile_picture_view_com_facebook_preset_size = 1;

		public static int[] CoordinatorLayout;

		public const int CoordinatorLayout_keylines = 0;

		public static int[] CoordinatorLayout_Layout;

		public const int CoordinatorLayout_Layout_android_layout_gravity = 0;

		public const int CoordinatorLayout_Layout_layout_anchor = 1;

		public const int CoordinatorLayout_Layout_layout_anchorGravity = 2;

		public const int CoordinatorLayout_Layout_layout_behavior = 3;

		public const int CoordinatorLayout_Layout_layout_dodgeInsetEdges = 4;

		public const int CoordinatorLayout_Layout_layout_insetEdge = 5;

		public const int CoordinatorLayout_Layout_layout_keyline = 6;

		public const int CoordinatorLayout_statusBarBackground = 1;

		public static int[] DefaultTimeBar;

		public const int DefaultTimeBar_ad_marker_color = 0;

		public const int DefaultTimeBar_ad_marker_width = 1;

		public const int DefaultTimeBar_bar_height = 2;

		public const int DefaultTimeBar_buffered_color = 3;

		public const int DefaultTimeBar_played_ad_marker_color = 4;

		public const int DefaultTimeBar_played_color = 5;

		public const int DefaultTimeBar_scrubber_color = 6;

		public const int DefaultTimeBar_scrubber_disabled_size = 7;

		public const int DefaultTimeBar_scrubber_dragged_size = 8;

		public const int DefaultTimeBar_scrubber_drawable = 9;

		public const int DefaultTimeBar_scrubber_enabled_size = 10;

		public const int DefaultTimeBar_touch_target_height = 11;

		public const int DefaultTimeBar_unplayed_color = 12;

		public static int[] DrawerArrowToggle;

		public const int DrawerArrowToggle_arrowHeadLength = 0;

		public const int DrawerArrowToggle_arrowShaftLength = 1;

		public const int DrawerArrowToggle_barLength = 2;

		public const int DrawerArrowToggle_color = 3;

		public const int DrawerArrowToggle_drawableSize = 4;

		public const int DrawerArrowToggle_gapBetweenBars = 5;

		public const int DrawerArrowToggle_spinBars = 6;

		public const int DrawerArrowToggle_thickness = 7;

		public static int[] FontFamily;

		public static int[] FontFamilyFont;

		public const int FontFamilyFont_android_font = 0;

		public const int FontFamilyFont_android_fontStyle = 2;

		public const int FontFamilyFont_android_fontVariationSettings = 4;

		public const int FontFamilyFont_android_fontWeight = 1;

		public const int FontFamilyFont_android_ttcIndex = 3;

		public const int FontFamilyFont_font = 5;

		public const int FontFamilyFont_fontStyle = 6;

		public const int FontFamilyFont_fontVariationSettings = 7;

		public const int FontFamilyFont_fontWeight = 8;

		public const int FontFamilyFont_ttcIndex = 9;

		public const int FontFamily_fontProviderAuthority = 0;

		public const int FontFamily_fontProviderCerts = 1;

		public const int FontFamily_fontProviderFetchStrategy = 2;

		public const int FontFamily_fontProviderFetchTimeout = 3;

		public const int FontFamily_fontProviderPackage = 4;

		public const int FontFamily_fontProviderQuery = 5;

		public static int[] GradientColor;

		public static int[] GradientColorItem;

		public const int GradientColorItem_android_color = 0;

		public const int GradientColorItem_android_offset = 1;

		public const int GradientColor_android_centerColor = 7;

		public const int GradientColor_android_centerX = 3;

		public const int GradientColor_android_centerY = 4;

		public const int GradientColor_android_endColor = 1;

		public const int GradientColor_android_endX = 10;

		public const int GradientColor_android_endY = 11;

		public const int GradientColor_android_gradientRadius = 5;

		public const int GradientColor_android_startColor = 0;

		public const int GradientColor_android_startX = 8;

		public const int GradientColor_android_startY = 9;

		public const int GradientColor_android_tileMode = 6;

		public const int GradientColor_android_type = 2;

		public static int[] LinearLayoutCompat;

		public const int LinearLayoutCompat_android_baselineAligned = 2;

		public const int LinearLayoutCompat_android_baselineAlignedChildIndex = 3;

		public const int LinearLayoutCompat_android_gravity = 0;

		public const int LinearLayoutCompat_android_orientation = 1;

		public const int LinearLayoutCompat_android_weightSum = 4;

		public const int LinearLayoutCompat_divider = 5;

		public const int LinearLayoutCompat_dividerPadding = 6;

		public static int[] LinearLayoutCompat_Layout;

		public const int LinearLayoutCompat_Layout_android_layout_gravity = 0;

		public const int LinearLayoutCompat_Layout_android_layout_height = 2;

		public const int LinearLayoutCompat_Layout_android_layout_weight = 3;

		public const int LinearLayoutCompat_Layout_android_layout_width = 1;

		public const int LinearLayoutCompat_measureWithLargestChild = 7;

		public const int LinearLayoutCompat_showDividers = 8;

		public static int[] ListPopupWindow;

		public const int ListPopupWindow_android_dropDownHorizontalOffset = 0;

		public const int ListPopupWindow_android_dropDownVerticalOffset = 1;

		public static int[] LoadingImageView;

		public const int LoadingImageView_circleCrop = 0;

		public const int LoadingImageView_imageAspectRatio = 1;

		public const int LoadingImageView_imageAspectRatioAdjust = 2;

		public static int[] MenuGroup;

		public const int MenuGroup_android_checkableBehavior = 5;

		public const int MenuGroup_android_enabled = 0;

		public const int MenuGroup_android_id = 1;

		public const int MenuGroup_android_menuCategory = 3;

		public const int MenuGroup_android_orderInCategory = 4;

		public const int MenuGroup_android_visible = 2;

		public static int[] MenuItem;

		public const int MenuItem_actionLayout = 13;

		public const int MenuItem_actionProviderClass = 14;

		public const int MenuItem_actionViewClass = 15;

		public const int MenuItem_alphabeticModifiers = 16;

		public const int MenuItem_android_alphabeticShortcut = 9;

		public const int MenuItem_android_checkable = 11;

		public const int MenuItem_android_checked = 3;

		public const int MenuItem_android_enabled = 1;

		public const int MenuItem_android_icon = 0;

		public const int MenuItem_android_id = 2;

		public const int MenuItem_android_menuCategory = 5;

		public const int MenuItem_android_numericShortcut = 10;

		public const int MenuItem_android_onClick = 12;

		public const int MenuItem_android_orderInCategory = 6;

		public const int MenuItem_android_title = 7;

		public const int MenuItem_android_titleCondensed = 8;

		public const int MenuItem_android_visible = 4;

		public const int MenuItem_contentDescription = 17;

		public const int MenuItem_iconTint = 18;

		public const int MenuItem_iconTintMode = 19;

		public const int MenuItem_numericModifiers = 20;

		public const int MenuItem_showAsAction = 21;

		public const int MenuItem_tooltipText = 22;

		public static int[] MenuView;

		public const int MenuView_android_headerBackground = 4;

		public const int MenuView_android_horizontalDivider = 2;

		public const int MenuView_android_itemBackground = 5;

		public const int MenuView_android_itemIconDisabledAlpha = 6;

		public const int MenuView_android_itemTextAppearance = 1;

		public const int MenuView_android_verticalDivider = 3;

		public const int MenuView_android_windowAnimationStyle = 0;

		public const int MenuView_preserveIconSpacing = 7;

		public const int MenuView_subMenuArrow = 8;

		public static int[] PlayerControlView;

		public const int PlayerControlView_controller_layout_id = 0;

		public const int PlayerControlView_fastforward_increment = 1;

		public const int PlayerControlView_repeat_toggle_modes = 2;

		public const int PlayerControlView_rewind_increment = 3;

		public const int PlayerControlView_show_shuffle_button = 4;

		public const int PlayerControlView_show_timeout = 5;

		public static int[] PlayerView;

		public const int PlayerView_auto_show = 0;

		public const int PlayerView_controller_layout_id = 1;

		public const int PlayerView_default_artwork = 2;

		public const int PlayerView_fastforward_increment = 3;

		public const int PlayerView_hide_during_ads = 4;

		public const int PlayerView_hide_on_touch = 5;

		public const int PlayerView_keep_content_on_player_reset = 6;

		public const int PlayerView_player_layout_id = 7;

		public const int PlayerView_repeat_toggle_modes = 8;

		public const int PlayerView_resize_mode = 9;

		public const int PlayerView_rewind_increment = 10;

		public const int PlayerView_show_buffering = 11;

		public const int PlayerView_show_shuffle_button = 12;

		public const int PlayerView_show_timeout = 13;

		public const int PlayerView_shutter_background_color = 14;

		public const int PlayerView_surface_type = 15;

		public const int PlayerView_use_artwork = 16;

		public const int PlayerView_use_controller = 17;

		public static int[] PopupWindow;

		public static int[] PopupWindowBackgroundState;

		public const int PopupWindowBackgroundState_state_above_anchor = 0;

		public const int PopupWindow_android_popupAnimationStyle = 1;

		public const int PopupWindow_android_popupBackground = 0;

		public const int PopupWindow_overlapAnchor = 2;

		public static int[] RecycleListView;

		public const int RecycleListView_paddingBottomNoButtons = 0;

		public const int RecycleListView_paddingTopNoTitle = 1;

		public static int[] RecyclerView;

		public const int RecyclerView_android_descendantFocusability = 1;

		public const int RecyclerView_android_orientation = 0;

		public const int RecyclerView_fastScrollEnabled = 2;

		public const int RecyclerView_fastScrollHorizontalThumbDrawable = 3;

		public const int RecyclerView_fastScrollHorizontalTrackDrawable = 4;

		public const int RecyclerView_fastScrollVerticalThumbDrawable = 5;

		public const int RecyclerView_fastScrollVerticalTrackDrawable = 6;

		public const int RecyclerView_layoutManager = 7;

		public const int RecyclerView_reverseLayout = 8;

		public const int RecyclerView_spanCount = 9;

		public const int RecyclerView_stackFromEnd = 10;

		public static int[] SearchView;

		public const int SearchView_android_focusable = 0;

		public const int SearchView_android_imeOptions = 3;

		public const int SearchView_android_inputType = 2;

		public const int SearchView_android_maxWidth = 1;

		public const int SearchView_closeIcon = 4;

		public const int SearchView_commitIcon = 5;

		public const int SearchView_defaultQueryHint = 6;

		public const int SearchView_goIcon = 7;

		public const int SearchView_iconifiedByDefault = 8;

		public const int SearchView_layout = 9;

		public const int SearchView_queryBackground = 10;

		public const int SearchView_queryHint = 11;

		public const int SearchView_searchHintIcon = 12;

		public const int SearchView_searchIcon = 13;

		public const int SearchView_submitBackground = 14;

		public const int SearchView_suggestionRowLayout = 15;

		public const int SearchView_voiceIcon = 16;

		public static int[] SignInButton;

		public const int SignInButton_buttonSize = 0;

		public const int SignInButton_colorScheme = 1;

		public const int SignInButton_scopeUris = 2;

		public static int[] Spinner;

		public const int Spinner_android_dropDownWidth = 3;

		public const int Spinner_android_entries = 0;

		public const int Spinner_android_popupBackground = 1;

		public const int Spinner_android_prompt = 2;

		public const int Spinner_popupTheme = 4;

		public static int[] StateListDrawable;

		public static int[] StateListDrawableItem;

		public const int StateListDrawableItem_android_drawable = 0;

		public const int StateListDrawable_android_constantSize = 3;

		public const int StateListDrawable_android_dither = 0;

		public const int StateListDrawable_android_enterFadeDuration = 4;

		public const int StateListDrawable_android_exitFadeDuration = 5;

		public const int StateListDrawable_android_variablePadding = 2;

		public const int StateListDrawable_android_visible = 1;

		public static int[] SwitchCompat;

		public const int SwitchCompat_android_textOff = 1;

		public const int SwitchCompat_android_textOn = 0;

		public const int SwitchCompat_android_thumb = 2;

		public const int SwitchCompat_showText = 3;

		public const int SwitchCompat_splitTrack = 4;

		public const int SwitchCompat_switchMinWidth = 5;

		public const int SwitchCompat_switchPadding = 6;

		public const int SwitchCompat_switchTextAppearance = 7;

		public const int SwitchCompat_thumbTextPadding = 8;

		public const int SwitchCompat_thumbTint = 9;

		public const int SwitchCompat_thumbTintMode = 10;

		public const int SwitchCompat_track = 11;

		public const int SwitchCompat_trackTint = 12;

		public const int SwitchCompat_trackTintMode = 13;

		public static int[] TextAppearance;

		public const int TextAppearance_android_fontFamily = 10;

		public const int TextAppearance_android_shadowColor = 6;

		public const int TextAppearance_android_shadowDx = 7;

		public const int TextAppearance_android_shadowDy = 8;

		public const int TextAppearance_android_shadowRadius = 9;

		public const int TextAppearance_android_textColor = 3;

		public const int TextAppearance_android_textColorHint = 4;

		public const int TextAppearance_android_textColorLink = 5;

		public const int TextAppearance_android_textSize = 0;

		public const int TextAppearance_android_textStyle = 2;

		public const int TextAppearance_android_typeface = 1;

		public const int TextAppearance_fontFamily = 11;

		public const int TextAppearance_textAllCaps = 12;

		public static int[] Toolbar;

		public const int Toolbar_android_gravity = 0;

		public const int Toolbar_android_minHeight = 1;

		public const int Toolbar_buttonGravity = 2;

		public const int Toolbar_collapseContentDescription = 3;

		public const int Toolbar_collapseIcon = 4;

		public const int Toolbar_contentInsetEnd = 5;

		public const int Toolbar_contentInsetEndWithActions = 6;

		public const int Toolbar_contentInsetLeft = 7;

		public const int Toolbar_contentInsetRight = 8;

		public const int Toolbar_contentInsetStart = 9;

		public const int Toolbar_contentInsetStartWithNavigation = 10;

		public const int Toolbar_logo = 11;

		public const int Toolbar_logoDescription = 12;

		public const int Toolbar_maxButtonHeight = 13;

		public const int Toolbar_navigationContentDescription = 14;

		public const int Toolbar_navigationIcon = 15;

		public const int Toolbar_popupTheme = 16;

		public const int Toolbar_subtitle = 17;

		public const int Toolbar_subtitleTextAppearance = 18;

		public const int Toolbar_subtitleTextColor = 19;

		public const int Toolbar_title = 20;

		public const int Toolbar_titleMargin = 21;

		public const int Toolbar_titleMarginBottom = 22;

		public const int Toolbar_titleMarginEnd = 23;

		public const int Toolbar_titleMargins = 26;

		public const int Toolbar_titleMarginStart = 24;

		public const int Toolbar_titleMarginTop = 25;

		public const int Toolbar_titleTextAppearance = 27;

		public const int Toolbar_titleTextColor = 28;

		public static int[] View;

		public static int[] ViewBackgroundHelper;

		public const int ViewBackgroundHelper_android_background = 0;

		public const int ViewBackgroundHelper_backgroundTint = 1;

		public const int ViewBackgroundHelper_backgroundTintMode = 2;

		public static int[] ViewStubCompat;

		public const int ViewStubCompat_android_id = 0;

		public const int ViewStubCompat_android_inflatedId = 2;

		public const int ViewStubCompat_android_layout = 1;

		public const int View_android_focusable = 1;

		public const int View_android_theme = 0;

		public const int View_paddingEnd = 2;

		public const int View_paddingStart = 3;

		public const int View_theme = 4;

		static Styleable()
		{
			ActionBar = new int[29]
			{
				2130837559, 2130837560, 2130837561, 2130837621, 2130837622, 2130837623, 2130837624, 2130837625, 2130837626, 2130837635,
				2130837641, 2130837642, 2130837653, 2130837675, 2130837676, 2130837679, 2130837680, 2130837681, 2130837688, 2130837691,
				2130837715, 2130837722, 2130837736, 2130837739, 2130837740, 2130837783, 2130837786, 2130837814, 2130837823
			};
			ActionBarLayout = new int[1] { 16842931 };
			ActionMenuItemView = new int[1] { 16843071 };
			ActionMenuView = new int[1] { -1 };
			ActionMode = new int[6] { 2130837559, 2130837560, 2130837592, 2130837675, 2130837786, 2130837823 };
			ActivityChooserView = new int[2] { 2130837654, 2130837689 };
			AdsAttrs = new int[3] { 2130837538, 2130837539, 2130837540 };
			AlertDialog = new int[8] { 16842994, 2130837574, 2130837575, 2130837706, 2130837707, 2130837719, 2130837766, 2130837771 };
			AnimatedStateListDrawableCompat = new int[6] { 16843036, 16843156, 16843157, 16843158, 16843532, 16843533 };
			AnimatedStateListDrawableItem = new int[2] { 16842960, 16843161 };
			AnimatedStateListDrawableTransition = new int[4] { 16843161, 16843849, 16843850, 16843851 };
			AppCompatImageView = new int[4] { 16843033, 2130837777, 2130837812, 2130837813 };
			AppCompatSeekBar = new int[4] { 16843074, 2130837809, 2130837810, 2130837811 };
			AppCompatTextHelper = new int[7] { 16842804, 16843117, 16843118, 16843119, 16843120, 16843666, 16843667 };
			AppCompatTextView = new int[11]
			{
				16842804, 2130837553, 2130837554, 2130837555, 2130837556, 2130837557, 2130837661, 2130837663, 2130837694, 2130837703,
				2130837793
			};
			AppCompatTheme = new int[121]
			{
				16842839, 16842926, 2130837504, 2130837505, 2130837506, 2130837507, 2130837508, 2130837509, 2130837510, 2130837511,
				2130837512, 2130837513, 2130837514, 2130837515, 2130837516, 2130837518, 2130837519, 2130837520, 2130837521, 2130837522,
				2130837523, 2130837524, 2130837525, 2130837526, 2130837527, 2130837528, 2130837529, 2130837530, 2130837531, 2130837532,
				2130837533, 2130837534, 2130837537, 2130837543, 2130837544, 2130837545, 2130837546, 2130837552, 2130837566, 2130837568,
				2130837569, 2130837570, 2130837571, 2130837572, 2130837577, 2130837578, 2130837588, 2130837589, 2130837596, 2130837597,
				2130837598, 2130837599, 2130837600, 2130837601, 2130837602, 2130837603, 2130837604, 2130837606, 2130837632, 2130837638,
				2130837639, 2130837640, 2130837643, 2130837645, 2130837648, 2130837649, 2130837650, 2130837651, 2130837652, 2130837679,
				2130837687, 2130837704, 2130837705, 2130837708, 2130837709, 2130837710, 2130837711, 2130837712, 2130837713, 2130837714,
				2130837729, 2130837730, 2130837731, 2130837735, 2130837737, 2130837743, 2130837744, 2130837745, 2130837746, 2130837759,
				2130837760, 2130837761, 2130837762, 2130837774, 2130837775, 2130837791, 2130837794, 2130837795, 2130837796, 2130837797,
				2130837798, 2130837799, 2130837800, 2130837801, 2130837802, 2130837803, 2130837824, 2130837825, 2130837826, 2130837827,
				2130837837, 2130837839, 2130837840, 2130837841, 2130837842, 2130837843, 2130837844, 2130837845, 2130837846, 2130837847,
				2130837848
			};
			AspectRatioFrameLayout = new int[1] { 2130837748 };
			ButtonBarLayout = new int[1] { 2130837547 };
			CardView = new int[13]
			{
				16843071, 16843072, 2130837581, 2130837582, 2130837583, 2130837584, 2130837585, 2130837586, 2130837627, 2130837628,
				2130837629, 2130837630, 2130837631
			};
			ColorStateListItem = new int[3] { 16843173, 16843551, 2130837548 };
			CompoundButton = new int[3] { 16843015, 2130837579, 2130837580 };
			com_facebook_like_view = new int[6] { 2130837607, 2130837609, 2130837610, 2130837614, 2130837615, 2130837617 };
			com_facebook_login_view = new int[4] { 2130837608, 2130837612, 2130837613, 2130837618 };
			com_facebook_profile_picture_view = new int[2] { 2130837611, 2130837616 };
			CoordinatorLayout = new int[2] { 2130837693, 2130837780 };
			CoordinatorLayout_Layout = new int[7] { 16842931, 2130837697, 2130837698, 2130837699, 2130837700, 2130837701, 2130837702 };
			DefaultTimeBar = new int[13]
			{
				2130837541, 2130837542, 2130837565, 2130837567, 2130837732, 2130837733, 2130837752, 2130837753, 2130837754, 2130837755,
				2130837756, 2130837829, 2130837834
			};
			DrawerArrowToggle = new int[8] { 2130837550, 2130837551, 2130837564, 2130837595, 2130837646, 2130837673, 2130837773, 2130837805 };
			FontFamily = new int[6] { 2130837664, 2130837665, 2130837666, 2130837667, 2130837668, 2130837669 };
			FontFamilyFont = new int[10] { 16844082, 16844083, 16844095, 16844143, 16844144, 2130837662, 2130837670, 2130837671, 2130837672, 2130837833 };
			GradientColor = new int[12]
			{
				16843165, 16843166, 16843169, 16843170, 16843171, 16843172, 16843265, 16843275, 16844048, 16844049,
				16844050, 16844051
			};
			GradientColorItem = new int[2] { 16843173, 16844052 };
			LinearLayoutCompat = new int[9] { 16842927, 16842948, 16843046, 16843047, 16843048, 2130837642, 2130837644, 2130837718, 2130837764 };
			LinearLayoutCompat_Layout = new int[4] { 16842931, 16842996, 16842997, 16843137 };
			ListPopupWindow = new int[2] { 16843436, 16843437 };
			LoadingImageView = new int[3] { 2130837590, 2130837685, 2130837686 };
			MenuGroup = new int[6] { 16842766, 16842960, 16843156, 16843230, 16843231, 16843232 };
			MenuItem = new int[23]
			{
				16842754, 16842766, 16842960, 16843014, 16843156, 16843230, 16843231, 16843233, 16843234, 16843235,
				16843236, 16843237, 16843375, 2130837517, 2130837535, 2130837536, 2130837549, 2130837620, 2130837682, 2130837683,
				2130837723, 2130837763, 2130837828
			};
			MenuView = new int[9] { 16842926, 16843052, 16843053, 16843054, 16843055, 16843056, 16843057, 2130837738, 2130837781 };
			PlayerControlView = new int[6] { 2130837633, 2130837660, 2130837747, 2130837750, 2130837768, 2130837769 };
			PlayerView = new int[18]
			{
				2130837558, 2130837633, 2130837637, 2130837660, 2130837677, 2130837678, 2130837692, 2130837734, 2130837747, 2130837748,
				2130837750, 2130837767, 2130837768, 2130837769, 2130837770, 2130837788, 2130837835, 2130837836
			};
			PopupWindow = new int[3] { 16843126, 16843465, 2130837724 };
			PopupWindowBackgroundState = new int[1] { 2130837779 };
			RecycleListView = new int[2] { 2130837725, 2130837728 };
			RecyclerView = new int[11]
			{
				16842948, 16842993, 2130837655, 2130837656, 2130837657, 2130837658, 2130837659, 2130837696, 2130837749, 2130837772,
				2130837778
			};
			SearchView = new int[17]
			{
				16842970, 16843039, 16843296, 16843364, 2130837591, 2130837619, 2130837636, 2130837674, 2130837684, 2130837695,
				2130837741, 2130837742, 2130837757, 2130837758, 2130837782, 2130837787, 2130837838
			};
			SignInButton = new int[3] { 2130837576, 2130837605, 2130837751 };
			Spinner = new int[5] { 16842930, 16843126, 16843131, 16843362, 2130837736 };
			StateListDrawable = new int[6] { 16843036, 16843156, 16843157, 16843158, 16843532, 16843533 };
			StateListDrawableItem = new int[1] { 16843161 };
			SwitchCompat = new int[14]
			{
				16843044, 16843045, 16843074, 2130837765, 2130837776, 2130837789, 2130837790, 2130837792, 2130837806, 2130837807,
				2130837808, 2130837830, 2130837831, 2130837832
			};
			TextAppearance = new int[13]
			{
				16842901, 16842902, 16842903, 16842904, 16842906, 16842907, 16843105, 16843106, 16843107, 16843108,
				16843692, 2130837663, 2130837793
			};
			Toolbar = new int[29]
			{
				16842927, 16843072, 2130837573, 2130837593, 2130837594, 2130837621, 2130837622, 2130837623, 2130837624, 2130837625,
				2130837626, 2130837715, 2130837716, 2130837717, 2130837720, 2130837721, 2130837736, 2130837783, 2130837784, 2130837785,
				2130837814, 2130837815, 2130837816, 2130837817, 2130837818, 2130837819, 2130837820, 2130837821, 2130837822
			};
			View = new int[5] { 16842752, 16842970, 2130837726, 2130837727, 2130837804 };
			ViewBackgroundHelper = new int[3] { 16842964, 2130837562, 2130837563 };
			ViewStubCompat = new int[3] { 16842960, 16842994, 16842995 };
			ResourceIdManager.UpdateIdValues();
		}

		private Styleable()
		{
		}
	}

	static Resource()
	{
		ResourceIdManager.UpdateIdValues();
	}

	public static void UpdateIdValues()
	{
		AnalyticsWrapper.Resource.Attribute.alpha = 2130837548;
		AnalyticsWrapper.Resource.Attribute.buttonSize = 2130837576;
		AnalyticsWrapper.Resource.Attribute.circleCrop = 2130837590;
		AnalyticsWrapper.Resource.Attribute.colorScheme = 2130837605;
		AnalyticsWrapper.Resource.Attribute.coordinatorLayoutStyle = 2130837634;
		AnalyticsWrapper.Resource.Attribute.font = 2130837662;
		AnalyticsWrapper.Resource.Attribute.fontProviderAuthority = 2130837664;
		AnalyticsWrapper.Resource.Attribute.fontProviderCerts = 2130837665;
		AnalyticsWrapper.Resource.Attribute.fontProviderFetchStrategy = 2130837666;
		AnalyticsWrapper.Resource.Attribute.fontProviderFetchTimeout = 2130837667;
		AnalyticsWrapper.Resource.Attribute.fontProviderPackage = 2130837668;
		AnalyticsWrapper.Resource.Attribute.fontProviderQuery = 2130837669;
		AnalyticsWrapper.Resource.Attribute.fontStyle = 2130837670;
		AnalyticsWrapper.Resource.Attribute.fontVariationSettings = 2130837671;
		AnalyticsWrapper.Resource.Attribute.fontWeight = 2130837672;
		AnalyticsWrapper.Resource.Attribute.imageAspectRatio = 2130837685;
		AnalyticsWrapper.Resource.Attribute.imageAspectRatioAdjust = 2130837686;
		AnalyticsWrapper.Resource.Attribute.keylines = 2130837693;
		AnalyticsWrapper.Resource.Attribute.layout_anchor = 2130837697;
		AnalyticsWrapper.Resource.Attribute.layout_anchorGravity = 2130837698;
		AnalyticsWrapper.Resource.Attribute.layout_behavior = 2130837699;
		AnalyticsWrapper.Resource.Attribute.layout_dodgeInsetEdges = 2130837700;
		AnalyticsWrapper.Resource.Attribute.layout_insetEdge = 2130837701;
		AnalyticsWrapper.Resource.Attribute.layout_keyline = 2130837702;
		AnalyticsWrapper.Resource.Attribute.scopeUris = 2130837751;
		AnalyticsWrapper.Resource.Attribute.statusBarBackground = 2130837780;
		AnalyticsWrapper.Resource.Attribute.ttcIndex = 2130837833;
		AnalyticsWrapper.Resource.Color.common_google_signin_btn_text_dark = 2130968639;
		AnalyticsWrapper.Resource.Color.common_google_signin_btn_text_dark_default = 2130968640;
		AnalyticsWrapper.Resource.Color.common_google_signin_btn_text_dark_disabled = 2130968641;
		AnalyticsWrapper.Resource.Color.common_google_signin_btn_text_dark_focused = 2130968642;
		AnalyticsWrapper.Resource.Color.common_google_signin_btn_text_dark_pressed = 2130968643;
		AnalyticsWrapper.Resource.Color.common_google_signin_btn_text_light = 2130968644;
		AnalyticsWrapper.Resource.Color.common_google_signin_btn_text_light_default = 2130968645;
		AnalyticsWrapper.Resource.Color.common_google_signin_btn_text_light_disabled = 2130968646;
		AnalyticsWrapper.Resource.Color.common_google_signin_btn_text_light_focused = 2130968647;
		AnalyticsWrapper.Resource.Color.common_google_signin_btn_text_light_pressed = 2130968648;
		AnalyticsWrapper.Resource.Color.common_google_signin_btn_tint = 2130968649;
		AnalyticsWrapper.Resource.Color.hockeyapp_background_header = 2130968662;
		AnalyticsWrapper.Resource.Color.hockeyapp_background_light = 2130968663;
		AnalyticsWrapper.Resource.Color.hockeyapp_background_white = 2130968664;
		AnalyticsWrapper.Resource.Color.hockeyapp_button_background = 2130968665;
		AnalyticsWrapper.Resource.Color.hockeyapp_button_background_pressed = 2130968666;
		AnalyticsWrapper.Resource.Color.hockeyapp_button_background_selected = 2130968667;
		AnalyticsWrapper.Resource.Color.hockeyapp_text_black = 2130968668;
		AnalyticsWrapper.Resource.Color.hockeyapp_text_light = 2130968669;
		AnalyticsWrapper.Resource.Color.hockeyapp_text_normal = 2130968670;
		AnalyticsWrapper.Resource.Color.hockeyapp_text_white = 2130968671;
		AnalyticsWrapper.Resource.Color.notification_action_color_filter = 2130968684;
		AnalyticsWrapper.Resource.Color.notification_icon_bg_color = 2130968685;
		AnalyticsWrapper.Resource.Color.notification_material_background_media_default_color = 2130968686;
		AnalyticsWrapper.Resource.Color.primary_text_default_material_dark = 2130968691;
		AnalyticsWrapper.Resource.Color.ripple_material_light = 2130968696;
		AnalyticsWrapper.Resource.Color.secondary_text_default_material_dark = 2130968697;
		AnalyticsWrapper.Resource.Color.secondary_text_default_material_light = 2130968698;
		AnalyticsWrapper.Resource.Dimension.compat_button_inset_horizontal_material = 2131034208;
		AnalyticsWrapper.Resource.Dimension.compat_button_inset_vertical_material = 2131034209;
		AnalyticsWrapper.Resource.Dimension.compat_button_padding_horizontal_material = 2131034210;
		AnalyticsWrapper.Resource.Dimension.compat_button_padding_vertical_material = 2131034211;
		AnalyticsWrapper.Resource.Dimension.compat_control_corner_material = 2131034212;
		AnalyticsWrapper.Resource.Dimension.compat_notification_large_icon_max_height = 2131034213;
		AnalyticsWrapper.Resource.Dimension.compat_notification_large_icon_max_width = 2131034214;
		AnalyticsWrapper.Resource.Dimension.notification_action_icon_size = 2131034232;
		AnalyticsWrapper.Resource.Dimension.notification_action_text_size = 2131034233;
		AnalyticsWrapper.Resource.Dimension.notification_big_circle_margin = 2131034234;
		AnalyticsWrapper.Resource.Dimension.notification_content_margin_start = 2131034235;
		AnalyticsWrapper.Resource.Dimension.notification_large_icon_height = 2131034236;
		AnalyticsWrapper.Resource.Dimension.notification_large_icon_width = 2131034237;
		AnalyticsWrapper.Resource.Dimension.notification_main_column_padding_top = 2131034238;
		AnalyticsWrapper.Resource.Dimension.notification_media_narrow_margin = 2131034239;
		AnalyticsWrapper.Resource.Dimension.notification_right_icon_size = 2131034240;
		AnalyticsWrapper.Resource.Dimension.notification_right_side_padding_top = 2131034241;
		AnalyticsWrapper.Resource.Dimension.notification_small_icon_background_padding = 2131034242;
		AnalyticsWrapper.Resource.Dimension.notification_small_icon_size_as_large = 2131034243;
		AnalyticsWrapper.Resource.Dimension.notification_subtext_size = 2131034244;
		AnalyticsWrapper.Resource.Dimension.notification_top_pad = 2131034245;
		AnalyticsWrapper.Resource.Dimension.notification_top_pad_large_text = 2131034246;
		AnalyticsWrapper.Resource.Dimension.subtitle_corner_radius = 2131034247;
		AnalyticsWrapper.Resource.Dimension.subtitle_outline_width = 2131034248;
		AnalyticsWrapper.Resource.Dimension.subtitle_shadow_offset = 2131034249;
		AnalyticsWrapper.Resource.Dimension.subtitle_shadow_radius = 2131034250;
		AnalyticsWrapper.Resource.Drawable.common_full_open_on_phone = 2131099756;
		AnalyticsWrapper.Resource.Drawable.common_google_signin_btn_icon_dark = 2131099757;
		AnalyticsWrapper.Resource.Drawable.common_google_signin_btn_icon_dark_focused = 2131099758;
		AnalyticsWrapper.Resource.Drawable.common_google_signin_btn_icon_dark_normal = 2131099759;
		AnalyticsWrapper.Resource.Drawable.common_google_signin_btn_icon_dark_normal_background = 2131099760;
		AnalyticsWrapper.Resource.Drawable.common_google_signin_btn_icon_disabled = 2131099761;
		AnalyticsWrapper.Resource.Drawable.common_google_signin_btn_icon_light = 2131099762;
		AnalyticsWrapper.Resource.Drawable.common_google_signin_btn_icon_light_focused = 2131099763;
		AnalyticsWrapper.Resource.Drawable.common_google_signin_btn_icon_light_normal = 2131099764;
		AnalyticsWrapper.Resource.Drawable.common_google_signin_btn_icon_light_normal_background = 2131099765;
		AnalyticsWrapper.Resource.Drawable.common_google_signin_btn_text_dark = 2131099766;
		AnalyticsWrapper.Resource.Drawable.common_google_signin_btn_text_dark_focused = 2131099767;
		AnalyticsWrapper.Resource.Drawable.common_google_signin_btn_text_dark_normal = 2131099768;
		AnalyticsWrapper.Resource.Drawable.common_google_signin_btn_text_dark_normal_background = 2131099769;
		AnalyticsWrapper.Resource.Drawable.common_google_signin_btn_text_disabled = 2131099770;
		AnalyticsWrapper.Resource.Drawable.common_google_signin_btn_text_light = 2131099771;
		AnalyticsWrapper.Resource.Drawable.common_google_signin_btn_text_light_focused = 2131099772;
		AnalyticsWrapper.Resource.Drawable.common_google_signin_btn_text_light_normal = 2131099773;
		AnalyticsWrapper.Resource.Drawable.common_google_signin_btn_text_light_normal_background = 2131099774;
		AnalyticsWrapper.Resource.Drawable.googleg_disabled_color_18 = 2131099803;
		AnalyticsWrapper.Resource.Drawable.googleg_standard_color_18 = 2131099804;
		AnalyticsWrapper.Resource.Drawable.hockeyapp_btn_background = 2131099805;
		AnalyticsWrapper.Resource.Drawable.notification_action_background = 2131099818;
		AnalyticsWrapper.Resource.Drawable.notification_bg = 2131099819;
		AnalyticsWrapper.Resource.Drawable.notification_bg_low = 2131099820;
		AnalyticsWrapper.Resource.Drawable.notification_bg_low_normal = 2131099821;
		AnalyticsWrapper.Resource.Drawable.notification_bg_low_pressed = 2131099822;
		AnalyticsWrapper.Resource.Drawable.notification_bg_normal = 2131099823;
		AnalyticsWrapper.Resource.Drawable.notification_bg_normal_pressed = 2131099824;
		AnalyticsWrapper.Resource.Drawable.notification_icon_background = 2131099825;
		AnalyticsWrapper.Resource.Drawable.notification_template_icon_bg = 2131099826;
		AnalyticsWrapper.Resource.Drawable.notification_template_icon_low_bg = 2131099827;
		AnalyticsWrapper.Resource.Drawable.notification_tile_bg = 2131099828;
		AnalyticsWrapper.Resource.Drawable.notify_panel_notification_icon_bg = 2131099829;
		AnalyticsWrapper.Resource.Id.action0 = 2131165193;
		AnalyticsWrapper.Resource.Id.actions = 2131165211;
		AnalyticsWrapper.Resource.Id.action_container = 2131165201;
		AnalyticsWrapper.Resource.Id.action_divider = 2131165203;
		AnalyticsWrapper.Resource.Id.action_image = 2131165204;
		AnalyticsWrapper.Resource.Id.action_text = 2131165210;
		AnalyticsWrapper.Resource.Id.adjust_height = 2131165214;
		AnalyticsWrapper.Resource.Id.adjust_width = 2131165215;
		AnalyticsWrapper.Resource.Id.all = 2131165217;
		AnalyticsWrapper.Resource.Id.async = 2131165219;
		AnalyticsWrapper.Resource.Id.auto = 2131165220;
		AnalyticsWrapper.Resource.Id.blocking = 2131165223;
		AnalyticsWrapper.Resource.Id.bottom = 2131165224;
		AnalyticsWrapper.Resource.Id.button_add_response = 2131165233;
		AnalyticsWrapper.Resource.Id.button_attachment = 2131165234;
		AnalyticsWrapper.Resource.Id.button_login = 2131165235;
		AnalyticsWrapper.Resource.Id.button_refresh = 2131165236;
		AnalyticsWrapper.Resource.Id.button_send = 2131165237;
		AnalyticsWrapper.Resource.Id.button_update = 2131165238;
		AnalyticsWrapper.Resource.Id.cancel_action = 2131165239;
		AnalyticsWrapper.Resource.Id.center = 2131165241;
		AnalyticsWrapper.Resource.Id.center_horizontal = 2131165242;
		AnalyticsWrapper.Resource.Id.center_vertical = 2131165243;
		AnalyticsWrapper.Resource.Id.chronometer = 2131165245;
		AnalyticsWrapper.Resource.Id.clip_horizontal = 2131165246;
		AnalyticsWrapper.Resource.Id.clip_vertical = 2131165247;
		AnalyticsWrapper.Resource.Id.dark = 2131165264;
		AnalyticsWrapper.Resource.Id.end = 2131165270;
		AnalyticsWrapper.Resource.Id.end_padder = 2131165271;
		AnalyticsWrapper.Resource.Id.fill = 2131165296;
		AnalyticsWrapper.Resource.Id.fill_horizontal = 2131165297;
		AnalyticsWrapper.Resource.Id.fill_vertical = 2131165298;
		AnalyticsWrapper.Resource.Id.forever = 2131165302;
		AnalyticsWrapper.Resource.Id.icon = 2131165306;
		AnalyticsWrapper.Resource.Id.icon_group = 2131165307;
		AnalyticsWrapper.Resource.Id.icon_only = 2131165308;
		AnalyticsWrapper.Resource.Id.info = 2131165311;
		AnalyticsWrapper.Resource.Id.input_email = 2131165313;
		AnalyticsWrapper.Resource.Id.input_message = 2131165314;
		AnalyticsWrapper.Resource.Id.input_name = 2131165315;
		AnalyticsWrapper.Resource.Id.input_password = 2131165316;
		AnalyticsWrapper.Resource.Id.input_subject = 2131165317;
		AnalyticsWrapper.Resource.Id.italic = 2131165318;
		AnalyticsWrapper.Resource.Id.label_author = 2131165320;
		AnalyticsWrapper.Resource.Id.label_date = 2131165321;
		AnalyticsWrapper.Resource.Id.label_last_updated = 2131165322;
		AnalyticsWrapper.Resource.Id.label_message = 2131165323;
		AnalyticsWrapper.Resource.Id.label_text = 2131165324;
		AnalyticsWrapper.Resource.Id.label_title = 2131165325;
		AnalyticsWrapper.Resource.Id.label_version = 2131165326;
		AnalyticsWrapper.Resource.Id.left = 2131165328;
		AnalyticsWrapper.Resource.Id.light = 2131165329;
		AnalyticsWrapper.Resource.Id.line1 = 2131165330;
		AnalyticsWrapper.Resource.Id.line3 = 2131165331;
		AnalyticsWrapper.Resource.Id.list_attachments = 2131165333;
		AnalyticsWrapper.Resource.Id.list_feedback_messages = 2131165334;
		AnalyticsWrapper.Resource.Id.media_actions = 2131165336;
		AnalyticsWrapper.Resource.Id.none = 2131165343;
		AnalyticsWrapper.Resource.Id.normal = 2131165344;
		AnalyticsWrapper.Resource.Id.notification_background = 2131165345;
		AnalyticsWrapper.Resource.Id.notification_main_column = 2131165346;
		AnalyticsWrapper.Resource.Id.notification_main_column_container = 2131165347;
		AnalyticsWrapper.Resource.Id.right = 2131165356;
		AnalyticsWrapper.Resource.Id.right_icon = 2131165357;
		AnalyticsWrapper.Resource.Id.right_side = 2131165358;
		AnalyticsWrapper.Resource.Id.standard = 2131165385;
		AnalyticsWrapper.Resource.Id.start = 2131165386;
		AnalyticsWrapper.Resource.Id.status_bar_latest_event_content = 2131165387;
		AnalyticsWrapper.Resource.Id.tag_transition_group = 2131165392;
		AnalyticsWrapper.Resource.Id.tag_unhandled_key_event_manager = 2131165393;
		AnalyticsWrapper.Resource.Id.tag_unhandled_key_listeners = 2131165394;
		AnalyticsWrapper.Resource.Id.text = 2131165395;
		AnalyticsWrapper.Resource.Id.text2 = 2131165396;
		AnalyticsWrapper.Resource.Id.text_headline = 2131165399;
		AnalyticsWrapper.Resource.Id.time = 2131165401;
		AnalyticsWrapper.Resource.Id.title = 2131165402;
		AnalyticsWrapper.Resource.Id.top = 2131165405;
		AnalyticsWrapper.Resource.Id.view_header = 2131165411;
		AnalyticsWrapper.Resource.Id.web_update_details = 2131165412;
		AnalyticsWrapper.Resource.Id.wide = 2131165414;
		AnalyticsWrapper.Resource.Id.wrapper_attachments = 2131165417;
		AnalyticsWrapper.Resource.Id.wrapper_feedback = 2131165418;
		AnalyticsWrapper.Resource.Id.wrapper_feedback_scroll = 2131165419;
		AnalyticsWrapper.Resource.Id.wrapper_messages = 2131165420;
		AnalyticsWrapper.Resource.Id.wrapper_messages_buttons = 2131165421;
		AnalyticsWrapper.Resource.Integer.cancel_button_image_alpha = 2131230722;
		AnalyticsWrapper.Resource.Integer.google_play_services_version = 2131230724;
		AnalyticsWrapper.Resource.Integer.status_bar_notification_info_maxnum = 2131230725;
		AnalyticsWrapper.Resource.Layout.hockeyapp_activity_expiry_info = 2131296297;
		AnalyticsWrapper.Resource.Layout.hockeyapp_activity_feedback = 2131296298;
		AnalyticsWrapper.Resource.Layout.hockeyapp_activity_login = 2131296299;
		AnalyticsWrapper.Resource.Layout.hockeyapp_activity_update = 2131296300;
		AnalyticsWrapper.Resource.Layout.hockeyapp_fragment_update = 2131296301;
		AnalyticsWrapper.Resource.Layout.hockeyapp_view_feedback_message = 2131296302;
		AnalyticsWrapper.Resource.Layout.notification_action = 2131296309;
		AnalyticsWrapper.Resource.Layout.notification_action_tombstone = 2131296310;
		AnalyticsWrapper.Resource.Layout.notification_media_action = 2131296311;
		AnalyticsWrapper.Resource.Layout.notification_media_cancel_action = 2131296312;
		AnalyticsWrapper.Resource.Layout.notification_template_big_media = 2131296313;
		AnalyticsWrapper.Resource.Layout.notification_template_big_media_custom = 2131296314;
		AnalyticsWrapper.Resource.Layout.notification_template_big_media_narrow = 2131296315;
		AnalyticsWrapper.Resource.Layout.notification_template_big_media_narrow_custom = 2131296316;
		AnalyticsWrapper.Resource.Layout.notification_template_custom_big = 2131296317;
		AnalyticsWrapper.Resource.Layout.notification_template_icon_group = 2131296318;
		AnalyticsWrapper.Resource.Layout.notification_template_lines_media = 2131296319;
		AnalyticsWrapper.Resource.Layout.notification_template_media = 2131296320;
		AnalyticsWrapper.Resource.Layout.notification_template_media_custom = 2131296321;
		AnalyticsWrapper.Resource.Layout.notification_template_part_chronometer = 2131296322;
		AnalyticsWrapper.Resource.Layout.notification_template_part_time = 2131296323;
		AnalyticsWrapper.Resource.String.common_google_play_services_enable_button = 2131427393;
		AnalyticsWrapper.Resource.String.common_google_play_services_enable_text = 2131427394;
		AnalyticsWrapper.Resource.String.common_google_play_services_enable_title = 2131427395;
		AnalyticsWrapper.Resource.String.common_google_play_services_install_button = 2131427396;
		AnalyticsWrapper.Resource.String.common_google_play_services_install_text = 2131427397;
		AnalyticsWrapper.Resource.String.common_google_play_services_install_title = 2131427398;
		AnalyticsWrapper.Resource.String.common_google_play_services_notification_channel_name = 2131427399;
		AnalyticsWrapper.Resource.String.common_google_play_services_notification_ticker = 2131427400;
		AnalyticsWrapper.Resource.String.common_google_play_services_unknown_issue = 2131427401;
		AnalyticsWrapper.Resource.String.common_google_play_services_unsupported_text = 2131427402;
		AnalyticsWrapper.Resource.String.common_google_play_services_update_button = 2131427403;
		AnalyticsWrapper.Resource.String.common_google_play_services_update_text = 2131427404;
		AnalyticsWrapper.Resource.String.common_google_play_services_update_title = 2131427405;
		AnalyticsWrapper.Resource.String.common_google_play_services_updating_text = 2131427406;
		AnalyticsWrapper.Resource.String.common_google_play_services_wear_update_text = 2131427407;
		AnalyticsWrapper.Resource.String.common_open_on_phone = 2131427408;
		AnalyticsWrapper.Resource.String.common_signin_button_text = 2131427409;
		AnalyticsWrapper.Resource.String.common_signin_button_text_long = 2131427410;
		AnalyticsWrapper.Resource.String.hockeyapp_crash_dialog_app_name_fallback = 2131427455;
		AnalyticsWrapper.Resource.String.hockeyapp_crash_dialog_message = 2131427456;
		AnalyticsWrapper.Resource.String.hockeyapp_crash_dialog_negative_button = 2131427457;
		AnalyticsWrapper.Resource.String.hockeyapp_crash_dialog_neutral_button = 2131427458;
		AnalyticsWrapper.Resource.String.hockeyapp_crash_dialog_positive_button = 2131427459;
		AnalyticsWrapper.Resource.String.hockeyapp_crash_dialog_title = 2131427460;
		AnalyticsWrapper.Resource.String.hockeyapp_dialog_error_message = 2131427461;
		AnalyticsWrapper.Resource.String.hockeyapp_dialog_error_title = 2131427462;
		AnalyticsWrapper.Resource.String.hockeyapp_dialog_negative_button = 2131427463;
		AnalyticsWrapper.Resource.String.hockeyapp_dialog_positive_button = 2131427464;
		AnalyticsWrapper.Resource.String.hockeyapp_download_failed_dialog_message = 2131427465;
		AnalyticsWrapper.Resource.String.hockeyapp_download_failed_dialog_negative_button = 2131427466;
		AnalyticsWrapper.Resource.String.hockeyapp_download_failed_dialog_positive_button = 2131427467;
		AnalyticsWrapper.Resource.String.hockeyapp_download_failed_dialog_title = 2131427468;
		AnalyticsWrapper.Resource.String.hockeyapp_error_no_network_message = 2131427469;
		AnalyticsWrapper.Resource.String.hockeyapp_expiry_info_text = 2131427470;
		AnalyticsWrapper.Resource.String.hockeyapp_expiry_info_title = 2131427471;
		AnalyticsWrapper.Resource.String.hockeyapp_feedback_attachment_added = 2131427474;
		AnalyticsWrapper.Resource.String.hockeyapp_feedback_attachment_button_text = 2131427475;
		AnalyticsWrapper.Resource.String.hockeyapp_feedback_attachment_error = 2131427476;
		AnalyticsWrapper.Resource.String.hockeyapp_feedback_attachment_loading = 2131427477;
		AnalyticsWrapper.Resource.String.hockeyapp_feedback_attachment_removed = 2131427479;
		AnalyticsWrapper.Resource.String.hockeyapp_feedback_attachment_remove_description = 2131427478;
		AnalyticsWrapper.Resource.String.hockeyapp_feedback_attach_file = 2131427472;
		AnalyticsWrapper.Resource.String.hockeyapp_feedback_attach_picture = 2131427473;
		AnalyticsWrapper.Resource.String.hockeyapp_feedback_email_hint = 2131427480;
		AnalyticsWrapper.Resource.String.hockeyapp_feedback_email_hint_required = 2131427481;
		AnalyticsWrapper.Resource.String.hockeyapp_feedback_failed_text = 2131427482;
		AnalyticsWrapper.Resource.String.hockeyapp_feedback_failed_title = 2131427483;
		AnalyticsWrapper.Resource.String.hockeyapp_feedback_fetching_feedback_text = 2131427484;
		AnalyticsWrapper.Resource.String.hockeyapp_feedback_generic_error = 2131427485;
		AnalyticsWrapper.Resource.String.hockeyapp_feedback_last_updated_text = 2131427486;
		AnalyticsWrapper.Resource.String.hockeyapp_feedback_max_attachments_allowed = 2131427487;
		AnalyticsWrapper.Resource.String.hockeyapp_feedback_message_hint = 2131427488;
		AnalyticsWrapper.Resource.String.hockeyapp_feedback_message_hint_required = 2131427489;
		AnalyticsWrapper.Resource.String.hockeyapp_feedback_name_hint = 2131427490;
		AnalyticsWrapper.Resource.String.hockeyapp_feedback_name_hint_required = 2131427491;
		AnalyticsWrapper.Resource.String.hockeyapp_feedback_refresh_button_text = 2131427492;
		AnalyticsWrapper.Resource.String.hockeyapp_feedback_response_button_text = 2131427493;
		AnalyticsWrapper.Resource.String.hockeyapp_feedback_select_file = 2131427494;
		AnalyticsWrapper.Resource.String.hockeyapp_feedback_select_picture = 2131427495;
		AnalyticsWrapper.Resource.String.hockeyapp_feedback_sending_feedback_text = 2131427499;
		AnalyticsWrapper.Resource.String.hockeyapp_feedback_send_button_text = 2131427496;
		AnalyticsWrapper.Resource.String.hockeyapp_feedback_send_generic_error = 2131427497;
		AnalyticsWrapper.Resource.String.hockeyapp_feedback_send_network_error = 2131427498;
		AnalyticsWrapper.Resource.String.hockeyapp_feedback_sent_toast = 2131427500;
		AnalyticsWrapper.Resource.String.hockeyapp_feedback_subject_hint = 2131427501;
		AnalyticsWrapper.Resource.String.hockeyapp_feedback_subject_hint_required = 2131427502;
		AnalyticsWrapper.Resource.String.hockeyapp_feedback_title = 2131427503;
		AnalyticsWrapper.Resource.String.hockeyapp_feedback_validate_email_empty = 2131427504;
		AnalyticsWrapper.Resource.String.hockeyapp_feedback_validate_email_error = 2131427505;
		AnalyticsWrapper.Resource.String.hockeyapp_feedback_validate_name_error = 2131427506;
		AnalyticsWrapper.Resource.String.hockeyapp_feedback_validate_subject_error = 2131427507;
		AnalyticsWrapper.Resource.String.hockeyapp_feedback_validate_text_error = 2131427508;
		AnalyticsWrapper.Resource.String.hockeyapp_login_email_hint = 2131427509;
		AnalyticsWrapper.Resource.String.hockeyapp_login_email_hint_required = 2131427510;
		AnalyticsWrapper.Resource.String.hockeyapp_login_headline_text = 2131427511;
		AnalyticsWrapper.Resource.String.hockeyapp_login_headline_text_email_only = 2131427512;
		AnalyticsWrapper.Resource.String.hockeyapp_login_login_button_text = 2131427513;
		AnalyticsWrapper.Resource.String.hockeyapp_login_missing_credentials_toast = 2131427514;
		AnalyticsWrapper.Resource.String.hockeyapp_login_password_hint = 2131427515;
		AnalyticsWrapper.Resource.String.hockeyapp_login_password_hint_required = 2131427516;
		AnalyticsWrapper.Resource.String.hockeyapp_paint_dialog_message = 2131427517;
		AnalyticsWrapper.Resource.String.hockeyapp_paint_dialog_negative_button = 2131427518;
		AnalyticsWrapper.Resource.String.hockeyapp_paint_dialog_neutral_button = 2131427519;
		AnalyticsWrapper.Resource.String.hockeyapp_paint_dialog_positive_button = 2131427520;
		AnalyticsWrapper.Resource.String.hockeyapp_paint_indicator_toast = 2131427521;
		AnalyticsWrapper.Resource.String.hockeyapp_paint_menu_clear = 2131427522;
		AnalyticsWrapper.Resource.String.hockeyapp_paint_menu_save = 2131427523;
		AnalyticsWrapper.Resource.String.hockeyapp_paint_menu_undo = 2131427524;
		AnalyticsWrapper.Resource.String.hockeyapp_permission_dialog_negative_button = 2131427525;
		AnalyticsWrapper.Resource.String.hockeyapp_permission_dialog_positive_button = 2131427526;
		AnalyticsWrapper.Resource.String.hockeyapp_permission_update_message = 2131427527;
		AnalyticsWrapper.Resource.String.hockeyapp_permission_update_title = 2131427528;
		AnalyticsWrapper.Resource.String.hockeyapp_update_button = 2131427529;
		AnalyticsWrapper.Resource.String.hockeyapp_update_dialog_message = 2131427530;
		AnalyticsWrapper.Resource.String.hockeyapp_update_dialog_negative_button = 2131427531;
		AnalyticsWrapper.Resource.String.hockeyapp_update_dialog_positive_button = 2131427532;
		AnalyticsWrapper.Resource.String.hockeyapp_update_dialog_title = 2131427533;
		AnalyticsWrapper.Resource.String.hockeyapp_update_mandatory_toast = 2131427534;
		AnalyticsWrapper.Resource.String.hockeyapp_update_version_details_label = 2131427535;
		AnalyticsWrapper.Resource.String.library_name = 2131427536;
		AnalyticsWrapper.Resource.String.status_bar_notification_info_overflow = 2131427547;
		AnalyticsWrapper.Resource.Style.HockeyApp_ButtonStyle = 2131493036;
		AnalyticsWrapper.Resource.Style.HockeyApp_EditTextStyle = 2131493037;
		AnalyticsWrapper.Resource.Style.HockeyApp_SingleLineInputStyle = 2131493038;
		AnalyticsWrapper.Resource.Style.TextAppearance_Compat_Notification = 2131493128;
		AnalyticsWrapper.Resource.Style.TextAppearance_Compat_Notification_Info = 2131493129;
		AnalyticsWrapper.Resource.Style.TextAppearance_Compat_Notification_Info_Media = 2131493130;
		AnalyticsWrapper.Resource.Style.TextAppearance_Compat_Notification_Line2 = 2131493131;
		AnalyticsWrapper.Resource.Style.TextAppearance_Compat_Notification_Line2_Media = 2131493132;
		AnalyticsWrapper.Resource.Style.TextAppearance_Compat_Notification_Media = 2131493133;
		AnalyticsWrapper.Resource.Style.TextAppearance_Compat_Notification_Time = 2131493134;
		AnalyticsWrapper.Resource.Style.TextAppearance_Compat_Notification_Time_Media = 2131493135;
		AnalyticsWrapper.Resource.Style.TextAppearance_Compat_Notification_Title = 2131493136;
		AnalyticsWrapper.Resource.Style.TextAppearance_Compat_Notification_Title_Media = 2131493137;
		AnalyticsWrapper.Resource.Style.Widget_Compat_NotificationActionContainer = 2131493242;
		AnalyticsWrapper.Resource.Style.Widget_Compat_NotificationActionText = 2131493243;
		AnalyticsWrapper.Resource.Style.Widget_Support_CoordinatorLayout = 2131493244;
		AnalyticsWrapper.Resource.Styleable.ColorStateListItem = Styleable.ColorStateListItem;
		AnalyticsWrapper.Resource.Styleable.ColorStateListItem_alpha = 2;
		AnalyticsWrapper.Resource.Styleable.ColorStateListItem_android_alpha = 1;
		AnalyticsWrapper.Resource.Styleable.ColorStateListItem_android_color = 0;
		AnalyticsWrapper.Resource.Styleable.CoordinatorLayout = Styleable.CoordinatorLayout;
		AnalyticsWrapper.Resource.Styleable.CoordinatorLayout_keylines = 0;
		AnalyticsWrapper.Resource.Styleable.CoordinatorLayout_Layout = Styleable.CoordinatorLayout_Layout;
		AnalyticsWrapper.Resource.Styleable.CoordinatorLayout_Layout_android_layout_gravity = 0;
		AnalyticsWrapper.Resource.Styleable.CoordinatorLayout_Layout_layout_anchor = 1;
		AnalyticsWrapper.Resource.Styleable.CoordinatorLayout_Layout_layout_anchorGravity = 2;
		AnalyticsWrapper.Resource.Styleable.CoordinatorLayout_Layout_layout_behavior = 3;
		AnalyticsWrapper.Resource.Styleable.CoordinatorLayout_Layout_layout_dodgeInsetEdges = 4;
		AnalyticsWrapper.Resource.Styleable.CoordinatorLayout_Layout_layout_insetEdge = 5;
		AnalyticsWrapper.Resource.Styleable.CoordinatorLayout_Layout_layout_keyline = 6;
		AnalyticsWrapper.Resource.Styleable.CoordinatorLayout_statusBarBackground = 1;
		AnalyticsWrapper.Resource.Styleable.FontFamily = Styleable.FontFamily;
		AnalyticsWrapper.Resource.Styleable.FontFamilyFont = Styleable.FontFamilyFont;
		AnalyticsWrapper.Resource.Styleable.FontFamilyFont_android_font = 0;
		AnalyticsWrapper.Resource.Styleable.FontFamilyFont_android_fontStyle = 2;
		AnalyticsWrapper.Resource.Styleable.FontFamilyFont_android_fontVariationSettings = 4;
		AnalyticsWrapper.Resource.Styleable.FontFamilyFont_android_fontWeight = 1;
		AnalyticsWrapper.Resource.Styleable.FontFamilyFont_android_ttcIndex = 3;
		AnalyticsWrapper.Resource.Styleable.FontFamilyFont_font = 5;
		AnalyticsWrapper.Resource.Styleable.FontFamilyFont_fontStyle = 6;
		AnalyticsWrapper.Resource.Styleable.FontFamilyFont_fontVariationSettings = 7;
		AnalyticsWrapper.Resource.Styleable.FontFamilyFont_fontWeight = 8;
		AnalyticsWrapper.Resource.Styleable.FontFamilyFont_ttcIndex = 9;
		AnalyticsWrapper.Resource.Styleable.FontFamily_fontProviderAuthority = 0;
		AnalyticsWrapper.Resource.Styleable.FontFamily_fontProviderCerts = 1;
		AnalyticsWrapper.Resource.Styleable.FontFamily_fontProviderFetchStrategy = 2;
		AnalyticsWrapper.Resource.Styleable.FontFamily_fontProviderFetchTimeout = 3;
		AnalyticsWrapper.Resource.Styleable.FontFamily_fontProviderPackage = 4;
		AnalyticsWrapper.Resource.Styleable.FontFamily_fontProviderQuery = 5;
		AnalyticsWrapper.Resource.Styleable.GradientColor = Styleable.GradientColor;
		AnalyticsWrapper.Resource.Styleable.GradientColorItem = Styleable.GradientColorItem;
		AnalyticsWrapper.Resource.Styleable.GradientColorItem_android_color = 0;
		AnalyticsWrapper.Resource.Styleable.GradientColorItem_android_offset = 1;
		AnalyticsWrapper.Resource.Styleable.GradientColor_android_centerColor = 7;
		AnalyticsWrapper.Resource.Styleable.GradientColor_android_centerX = 3;
		AnalyticsWrapper.Resource.Styleable.GradientColor_android_centerY = 4;
		AnalyticsWrapper.Resource.Styleable.GradientColor_android_endColor = 1;
		AnalyticsWrapper.Resource.Styleable.GradientColor_android_endX = 10;
		AnalyticsWrapper.Resource.Styleable.GradientColor_android_endY = 11;
		AnalyticsWrapper.Resource.Styleable.GradientColor_android_gradientRadius = 5;
		AnalyticsWrapper.Resource.Styleable.GradientColor_android_startColor = 0;
		AnalyticsWrapper.Resource.Styleable.GradientColor_android_startX = 8;
		AnalyticsWrapper.Resource.Styleable.GradientColor_android_startY = 9;
		AnalyticsWrapper.Resource.Styleable.GradientColor_android_tileMode = 6;
		AnalyticsWrapper.Resource.Styleable.GradientColor_android_type = 2;
		AnalyticsWrapper.Resource.Styleable.LoadingImageView = Styleable.LoadingImageView;
		AnalyticsWrapper.Resource.Styleable.LoadingImageView_circleCrop = 0;
		AnalyticsWrapper.Resource.Styleable.LoadingImageView_imageAspectRatio = 1;
		AnalyticsWrapper.Resource.Styleable.LoadingImageView_imageAspectRatioAdjust = 2;
		AnalyticsWrapper.Resource.Styleable.SignInButton = Styleable.SignInButton;
		AnalyticsWrapper.Resource.Styleable.SignInButton_buttonSize = 0;
		AnalyticsWrapper.Resource.Styleable.SignInButton_colorScheme = 1;
		AnalyticsWrapper.Resource.Styleable.SignInButton_scopeUris = 2;
		IAPAndroid.Resource.String.ApplicationName = 2131427328;
		IAPAndroid.Resource.String.Hello = 2131427329;
		IAPAndroid.Resource.String.library_name = 2131427536;
		PixelCharacterAndroid.Resource.String.ApplicationName = 2131427328;
		PixelCharacterAndroid.Resource.String.Hello = 2131427329;
		SEngineAndroid.Resource.Color.hockeyapp_background_header = 2130968662;
		SEngineAndroid.Resource.Color.hockeyapp_background_light = 2130968663;
		SEngineAndroid.Resource.Color.hockeyapp_background_white = 2130968664;
		SEngineAndroid.Resource.Color.hockeyapp_button_background = 2130968665;
		SEngineAndroid.Resource.Color.hockeyapp_button_background_pressed = 2130968666;
		SEngineAndroid.Resource.Color.hockeyapp_button_background_selected = 2130968667;
		SEngineAndroid.Resource.Color.hockeyapp_text_black = 2130968668;
		SEngineAndroid.Resource.Color.hockeyapp_text_light = 2130968669;
		SEngineAndroid.Resource.Color.hockeyapp_text_normal = 2130968670;
		SEngineAndroid.Resource.Color.hockeyapp_text_white = 2130968671;
		SEngineAndroid.Resource.Drawable.hockeyapp_btn_background = 2131099805;
		SEngineAndroid.Resource.Id.button_add_response = 2131165233;
		SEngineAndroid.Resource.Id.button_attachment = 2131165234;
		SEngineAndroid.Resource.Id.button_login = 2131165235;
		SEngineAndroid.Resource.Id.button_refresh = 2131165236;
		SEngineAndroid.Resource.Id.button_send = 2131165237;
		SEngineAndroid.Resource.Id.button_update = 2131165238;
		SEngineAndroid.Resource.Id.input_email = 2131165313;
		SEngineAndroid.Resource.Id.input_message = 2131165314;
		SEngineAndroid.Resource.Id.input_name = 2131165315;
		SEngineAndroid.Resource.Id.input_password = 2131165316;
		SEngineAndroid.Resource.Id.input_subject = 2131165317;
		SEngineAndroid.Resource.Id.label_author = 2131165320;
		SEngineAndroid.Resource.Id.label_date = 2131165321;
		SEngineAndroid.Resource.Id.label_last_updated = 2131165322;
		SEngineAndroid.Resource.Id.label_message = 2131165323;
		SEngineAndroid.Resource.Id.label_text = 2131165324;
		SEngineAndroid.Resource.Id.label_title = 2131165325;
		SEngineAndroid.Resource.Id.label_version = 2131165326;
		SEngineAndroid.Resource.Id.list_attachments = 2131165333;
		SEngineAndroid.Resource.Id.list_feedback_messages = 2131165334;
		SEngineAndroid.Resource.Id.text_headline = 2131165399;
		SEngineAndroid.Resource.Id.view_header = 2131165411;
		SEngineAndroid.Resource.Id.web_update_details = 2131165412;
		SEngineAndroid.Resource.Id.wrapper_attachments = 2131165417;
		SEngineAndroid.Resource.Id.wrapper_feedback = 2131165418;
		SEngineAndroid.Resource.Id.wrapper_feedback_scroll = 2131165419;
		SEngineAndroid.Resource.Id.wrapper_messages = 2131165420;
		SEngineAndroid.Resource.Id.wrapper_messages_buttons = 2131165421;
		SEngineAndroid.Resource.Layout.hockeyapp_activity_expiry_info = 2131296297;
		SEngineAndroid.Resource.Layout.hockeyapp_activity_feedback = 2131296298;
		SEngineAndroid.Resource.Layout.hockeyapp_activity_login = 2131296299;
		SEngineAndroid.Resource.Layout.hockeyapp_activity_update = 2131296300;
		SEngineAndroid.Resource.Layout.hockeyapp_fragment_update = 2131296301;
		SEngineAndroid.Resource.Layout.hockeyapp_view_feedback_message = 2131296302;
		SEngineAndroid.Resource.String.ApplicationName = 2131427328;
		SEngineAndroid.Resource.String.Hello = 2131427329;
		SEngineAndroid.Resource.String.hockeyapp_crash_dialog_app_name_fallback = 2131427455;
		SEngineAndroid.Resource.String.hockeyapp_crash_dialog_message = 2131427456;
		SEngineAndroid.Resource.String.hockeyapp_crash_dialog_negative_button = 2131427457;
		SEngineAndroid.Resource.String.hockeyapp_crash_dialog_neutral_button = 2131427458;
		SEngineAndroid.Resource.String.hockeyapp_crash_dialog_positive_button = 2131427459;
		SEngineAndroid.Resource.String.hockeyapp_crash_dialog_title = 2131427460;
		SEngineAndroid.Resource.String.hockeyapp_dialog_error_message = 2131427461;
		SEngineAndroid.Resource.String.hockeyapp_dialog_error_title = 2131427462;
		SEngineAndroid.Resource.String.hockeyapp_dialog_negative_button = 2131427463;
		SEngineAndroid.Resource.String.hockeyapp_dialog_positive_button = 2131427464;
		SEngineAndroid.Resource.String.hockeyapp_download_failed_dialog_message = 2131427465;
		SEngineAndroid.Resource.String.hockeyapp_download_failed_dialog_negative_button = 2131427466;
		SEngineAndroid.Resource.String.hockeyapp_download_failed_dialog_positive_button = 2131427467;
		SEngineAndroid.Resource.String.hockeyapp_download_failed_dialog_title = 2131427468;
		SEngineAndroid.Resource.String.hockeyapp_error_no_network_message = 2131427469;
		SEngineAndroid.Resource.String.hockeyapp_expiry_info_text = 2131427470;
		SEngineAndroid.Resource.String.hockeyapp_expiry_info_title = 2131427471;
		SEngineAndroid.Resource.String.hockeyapp_feedback_attachment_added = 2131427474;
		SEngineAndroid.Resource.String.hockeyapp_feedback_attachment_button_text = 2131427475;
		SEngineAndroid.Resource.String.hockeyapp_feedback_attachment_error = 2131427476;
		SEngineAndroid.Resource.String.hockeyapp_feedback_attachment_loading = 2131427477;
		SEngineAndroid.Resource.String.hockeyapp_feedback_attachment_removed = 2131427479;
		SEngineAndroid.Resource.String.hockeyapp_feedback_attachment_remove_description = 2131427478;
		SEngineAndroid.Resource.String.hockeyapp_feedback_attach_file = 2131427472;
		SEngineAndroid.Resource.String.hockeyapp_feedback_attach_picture = 2131427473;
		SEngineAndroid.Resource.String.hockeyapp_feedback_email_hint = 2131427480;
		SEngineAndroid.Resource.String.hockeyapp_feedback_email_hint_required = 2131427481;
		SEngineAndroid.Resource.String.hockeyapp_feedback_failed_text = 2131427482;
		SEngineAndroid.Resource.String.hockeyapp_feedback_failed_title = 2131427483;
		SEngineAndroid.Resource.String.hockeyapp_feedback_fetching_feedback_text = 2131427484;
		SEngineAndroid.Resource.String.hockeyapp_feedback_generic_error = 2131427485;
		SEngineAndroid.Resource.String.hockeyapp_feedback_last_updated_text = 2131427486;
		SEngineAndroid.Resource.String.hockeyapp_feedback_max_attachments_allowed = 2131427487;
		SEngineAndroid.Resource.String.hockeyapp_feedback_message_hint = 2131427488;
		SEngineAndroid.Resource.String.hockeyapp_feedback_message_hint_required = 2131427489;
		SEngineAndroid.Resource.String.hockeyapp_feedback_name_hint = 2131427490;
		SEngineAndroid.Resource.String.hockeyapp_feedback_name_hint_required = 2131427491;
		SEngineAndroid.Resource.String.hockeyapp_feedback_refresh_button_text = 2131427492;
		SEngineAndroid.Resource.String.hockeyapp_feedback_response_button_text = 2131427493;
		SEngineAndroid.Resource.String.hockeyapp_feedback_select_file = 2131427494;
		SEngineAndroid.Resource.String.hockeyapp_feedback_select_picture = 2131427495;
		SEngineAndroid.Resource.String.hockeyapp_feedback_sending_feedback_text = 2131427499;
		SEngineAndroid.Resource.String.hockeyapp_feedback_send_button_text = 2131427496;
		SEngineAndroid.Resource.String.hockeyapp_feedback_send_generic_error = 2131427497;
		SEngineAndroid.Resource.String.hockeyapp_feedback_send_network_error = 2131427498;
		SEngineAndroid.Resource.String.hockeyapp_feedback_sent_toast = 2131427500;
		SEngineAndroid.Resource.String.hockeyapp_feedback_subject_hint = 2131427501;
		SEngineAndroid.Resource.String.hockeyapp_feedback_subject_hint_required = 2131427502;
		SEngineAndroid.Resource.String.hockeyapp_feedback_title = 2131427503;
		SEngineAndroid.Resource.String.hockeyapp_feedback_validate_email_empty = 2131427504;
		SEngineAndroid.Resource.String.hockeyapp_feedback_validate_email_error = 2131427505;
		SEngineAndroid.Resource.String.hockeyapp_feedback_validate_name_error = 2131427506;
		SEngineAndroid.Resource.String.hockeyapp_feedback_validate_subject_error = 2131427507;
		SEngineAndroid.Resource.String.hockeyapp_feedback_validate_text_error = 2131427508;
		SEngineAndroid.Resource.String.hockeyapp_login_email_hint = 2131427509;
		SEngineAndroid.Resource.String.hockeyapp_login_email_hint_required = 2131427510;
		SEngineAndroid.Resource.String.hockeyapp_login_headline_text = 2131427511;
		SEngineAndroid.Resource.String.hockeyapp_login_headline_text_email_only = 2131427512;
		SEngineAndroid.Resource.String.hockeyapp_login_login_button_text = 2131427513;
		SEngineAndroid.Resource.String.hockeyapp_login_missing_credentials_toast = 2131427514;
		SEngineAndroid.Resource.String.hockeyapp_login_password_hint = 2131427515;
		SEngineAndroid.Resource.String.hockeyapp_login_password_hint_required = 2131427516;
		SEngineAndroid.Resource.String.hockeyapp_paint_dialog_message = 2131427517;
		SEngineAndroid.Resource.String.hockeyapp_paint_dialog_negative_button = 2131427518;
		SEngineAndroid.Resource.String.hockeyapp_paint_dialog_neutral_button = 2131427519;
		SEngineAndroid.Resource.String.hockeyapp_paint_dialog_positive_button = 2131427520;
		SEngineAndroid.Resource.String.hockeyapp_paint_indicator_toast = 2131427521;
		SEngineAndroid.Resource.String.hockeyapp_paint_menu_clear = 2131427522;
		SEngineAndroid.Resource.String.hockeyapp_paint_menu_save = 2131427523;
		SEngineAndroid.Resource.String.hockeyapp_paint_menu_undo = 2131427524;
		SEngineAndroid.Resource.String.hockeyapp_permission_dialog_negative_button = 2131427525;
		SEngineAndroid.Resource.String.hockeyapp_permission_dialog_positive_button = 2131427526;
		SEngineAndroid.Resource.String.hockeyapp_permission_update_message = 2131427527;
		SEngineAndroid.Resource.String.hockeyapp_permission_update_title = 2131427528;
		SEngineAndroid.Resource.String.hockeyapp_update_button = 2131427529;
		SEngineAndroid.Resource.String.hockeyapp_update_dialog_message = 2131427530;
		SEngineAndroid.Resource.String.hockeyapp_update_dialog_negative_button = 2131427531;
		SEngineAndroid.Resource.String.hockeyapp_update_dialog_positive_button = 2131427532;
		SEngineAndroid.Resource.String.hockeyapp_update_dialog_title = 2131427533;
		SEngineAndroid.Resource.String.hockeyapp_update_mandatory_toast = 2131427534;
		SEngineAndroid.Resource.String.hockeyapp_update_version_details_label = 2131427535;
		SEngineAndroid.Resource.String.library_name = 2131427536;
		SEngineAndroid.Resource.Style.HockeyApp_ButtonStyle = 2131493036;
		SEngineAndroid.Resource.Style.HockeyApp_EditTextStyle = 2131493037;
		SEngineAndroid.Resource.Style.HockeyApp_SingleLineInputStyle = 2131493038;
		SocialManager.Resource.Animation.abc_fade_in = 2130771968;
		SocialManager.Resource.Animation.abc_fade_out = 2130771969;
		SocialManager.Resource.Animation.abc_grow_fade_in_from_bottom = 2130771970;
		SocialManager.Resource.Animation.abc_popup_enter = 2130771971;
		SocialManager.Resource.Animation.abc_popup_exit = 2130771972;
		SocialManager.Resource.Animation.abc_shrink_fade_out_from_bottom = 2130771973;
		SocialManager.Resource.Animation.abc_slide_in_bottom = 2130771974;
		SocialManager.Resource.Animation.abc_slide_in_top = 2130771975;
		SocialManager.Resource.Animation.abc_slide_out_bottom = 2130771976;
		SocialManager.Resource.Animation.abc_slide_out_top = 2130771977;
		SocialManager.Resource.Animation.abc_tooltip_enter = 2130771978;
		SocialManager.Resource.Animation.abc_tooltip_exit = 2130771979;
		SocialManager.Resource.Attribute.actionBarDivider = 2130837504;
		SocialManager.Resource.Attribute.actionBarItemBackground = 2130837505;
		SocialManager.Resource.Attribute.actionBarPopupTheme = 2130837506;
		SocialManager.Resource.Attribute.actionBarSize = 2130837507;
		SocialManager.Resource.Attribute.actionBarSplitStyle = 2130837508;
		SocialManager.Resource.Attribute.actionBarStyle = 2130837509;
		SocialManager.Resource.Attribute.actionBarTabBarStyle = 2130837510;
		SocialManager.Resource.Attribute.actionBarTabStyle = 2130837511;
		SocialManager.Resource.Attribute.actionBarTabTextStyle = 2130837512;
		SocialManager.Resource.Attribute.actionBarTheme = 2130837513;
		SocialManager.Resource.Attribute.actionBarWidgetTheme = 2130837514;
		SocialManager.Resource.Attribute.actionButtonStyle = 2130837515;
		SocialManager.Resource.Attribute.actionDropDownStyle = 2130837516;
		SocialManager.Resource.Attribute.actionLayout = 2130837517;
		SocialManager.Resource.Attribute.actionMenuTextAppearance = 2130837518;
		SocialManager.Resource.Attribute.actionMenuTextColor = 2130837519;
		SocialManager.Resource.Attribute.actionModeBackground = 2130837520;
		SocialManager.Resource.Attribute.actionModeCloseButtonStyle = 2130837521;
		SocialManager.Resource.Attribute.actionModeCloseDrawable = 2130837522;
		SocialManager.Resource.Attribute.actionModeCopyDrawable = 2130837523;
		SocialManager.Resource.Attribute.actionModeCutDrawable = 2130837524;
		SocialManager.Resource.Attribute.actionModeFindDrawable = 2130837525;
		SocialManager.Resource.Attribute.actionModePasteDrawable = 2130837526;
		SocialManager.Resource.Attribute.actionModePopupWindowStyle = 2130837527;
		SocialManager.Resource.Attribute.actionModeSelectAllDrawable = 2130837528;
		SocialManager.Resource.Attribute.actionModeShareDrawable = 2130837529;
		SocialManager.Resource.Attribute.actionModeSplitBackground = 2130837530;
		SocialManager.Resource.Attribute.actionModeStyle = 2130837531;
		SocialManager.Resource.Attribute.actionModeWebSearchDrawable = 2130837532;
		SocialManager.Resource.Attribute.actionOverflowButtonStyle = 2130837533;
		SocialManager.Resource.Attribute.actionOverflowMenuStyle = 2130837534;
		SocialManager.Resource.Attribute.actionProviderClass = 2130837535;
		SocialManager.Resource.Attribute.actionViewClass = 2130837536;
		SocialManager.Resource.Attribute.activityChooserViewStyle = 2130837537;
		SocialManager.Resource.Attribute.alertDialogButtonGroupStyle = 2130837543;
		SocialManager.Resource.Attribute.alertDialogCenterButtons = 2130837544;
		SocialManager.Resource.Attribute.alertDialogStyle = 2130837545;
		SocialManager.Resource.Attribute.alertDialogTheme = 2130837546;
		SocialManager.Resource.Attribute.allowStacking = 2130837547;
		SocialManager.Resource.Attribute.alpha = 2130837548;
		SocialManager.Resource.Attribute.alphabeticModifiers = 2130837549;
		SocialManager.Resource.Attribute.arrowHeadLength = 2130837550;
		SocialManager.Resource.Attribute.arrowShaftLength = 2130837551;
		SocialManager.Resource.Attribute.autoCompleteTextViewStyle = 2130837552;
		SocialManager.Resource.Attribute.autoSizeMaxTextSize = 2130837553;
		SocialManager.Resource.Attribute.autoSizeMinTextSize = 2130837554;
		SocialManager.Resource.Attribute.autoSizePresetSizes = 2130837555;
		SocialManager.Resource.Attribute.autoSizeStepGranularity = 2130837556;
		SocialManager.Resource.Attribute.autoSizeTextType = 2130837557;
		SocialManager.Resource.Attribute.background = 2130837559;
		SocialManager.Resource.Attribute.backgroundSplit = 2130837560;
		SocialManager.Resource.Attribute.backgroundStacked = 2130837561;
		SocialManager.Resource.Attribute.backgroundTint = 2130837562;
		SocialManager.Resource.Attribute.backgroundTintMode = 2130837563;
		SocialManager.Resource.Attribute.barLength = 2130837564;
		SocialManager.Resource.Attribute.borderlessButtonStyle = 2130837566;
		SocialManager.Resource.Attribute.buttonBarButtonStyle = 2130837568;
		SocialManager.Resource.Attribute.buttonBarNegativeButtonStyle = 2130837569;
		SocialManager.Resource.Attribute.buttonBarNeutralButtonStyle = 2130837570;
		SocialManager.Resource.Attribute.buttonBarPositiveButtonStyle = 2130837571;
		SocialManager.Resource.Attribute.buttonBarStyle = 2130837572;
		SocialManager.Resource.Attribute.buttonGravity = 2130837573;
		SocialManager.Resource.Attribute.buttonIconDimen = 2130837574;
		SocialManager.Resource.Attribute.buttonPanelSideLayout = 2130837575;
		SocialManager.Resource.Attribute.buttonSize = 2130837576;
		SocialManager.Resource.Attribute.buttonStyle = 2130837577;
		SocialManager.Resource.Attribute.buttonStyleSmall = 2130837578;
		SocialManager.Resource.Attribute.buttonTint = 2130837579;
		SocialManager.Resource.Attribute.buttonTintMode = 2130837580;
		SocialManager.Resource.Attribute.cardBackgroundColor = 2130837581;
		SocialManager.Resource.Attribute.cardCornerRadius = 2130837582;
		SocialManager.Resource.Attribute.cardElevation = 2130837583;
		SocialManager.Resource.Attribute.cardMaxElevation = 2130837584;
		SocialManager.Resource.Attribute.cardPreventCornerOverlap = 2130837585;
		SocialManager.Resource.Attribute.cardUseCompatPadding = 2130837586;
		SocialManager.Resource.Attribute.cardViewStyle = 2130837587;
		SocialManager.Resource.Attribute.checkboxStyle = 2130837588;
		SocialManager.Resource.Attribute.checkedTextViewStyle = 2130837589;
		SocialManager.Resource.Attribute.circleCrop = 2130837590;
		SocialManager.Resource.Attribute.closeIcon = 2130837591;
		SocialManager.Resource.Attribute.closeItemLayout = 2130837592;
		SocialManager.Resource.Attribute.collapseContentDescription = 2130837593;
		SocialManager.Resource.Attribute.collapseIcon = 2130837594;
		SocialManager.Resource.Attribute.color = 2130837595;
		SocialManager.Resource.Attribute.colorAccent = 2130837596;
		SocialManager.Resource.Attribute.colorBackgroundFloating = 2130837597;
		SocialManager.Resource.Attribute.colorButtonNormal = 2130837598;
		SocialManager.Resource.Attribute.colorControlActivated = 2130837599;
		SocialManager.Resource.Attribute.colorControlHighlight = 2130837600;
		SocialManager.Resource.Attribute.colorControlNormal = 2130837601;
		SocialManager.Resource.Attribute.colorError = 2130837602;
		SocialManager.Resource.Attribute.colorPrimary = 2130837603;
		SocialManager.Resource.Attribute.colorPrimaryDark = 2130837604;
		SocialManager.Resource.Attribute.colorScheme = 2130837605;
		SocialManager.Resource.Attribute.colorSwitchThumbNormal = 2130837606;
		SocialManager.Resource.Attribute.commitIcon = 2130837619;
		SocialManager.Resource.Attribute.com_facebook_auxiliary_view_position = 2130837607;
		SocialManager.Resource.Attribute.com_facebook_confirm_logout = 2130837608;
		SocialManager.Resource.Attribute.com_facebook_foreground_color = 2130837609;
		SocialManager.Resource.Attribute.com_facebook_horizontal_alignment = 2130837610;
		SocialManager.Resource.Attribute.com_facebook_is_cropped = 2130837611;
		SocialManager.Resource.Attribute.com_facebook_login_text = 2130837612;
		SocialManager.Resource.Attribute.com_facebook_logout_text = 2130837613;
		SocialManager.Resource.Attribute.com_facebook_object_id = 2130837614;
		SocialManager.Resource.Attribute.com_facebook_object_type = 2130837615;
		SocialManager.Resource.Attribute.com_facebook_preset_size = 2130837616;
		SocialManager.Resource.Attribute.com_facebook_style = 2130837617;
		SocialManager.Resource.Attribute.com_facebook_tooltip_mode = 2130837618;
		SocialManager.Resource.Attribute.contentDescription = 2130837620;
		SocialManager.Resource.Attribute.contentInsetEnd = 2130837621;
		SocialManager.Resource.Attribute.contentInsetEndWithActions = 2130837622;
		SocialManager.Resource.Attribute.contentInsetLeft = 2130837623;
		SocialManager.Resource.Attribute.contentInsetRight = 2130837624;
		SocialManager.Resource.Attribute.contentInsetStart = 2130837625;
		SocialManager.Resource.Attribute.contentInsetStartWithNavigation = 2130837626;
		SocialManager.Resource.Attribute.contentPadding = 2130837627;
		SocialManager.Resource.Attribute.contentPaddingBottom = 2130837628;
		SocialManager.Resource.Attribute.contentPaddingLeft = 2130837629;
		SocialManager.Resource.Attribute.contentPaddingRight = 2130837630;
		SocialManager.Resource.Attribute.contentPaddingTop = 2130837631;
		SocialManager.Resource.Attribute.controlBackground = 2130837632;
		SocialManager.Resource.Attribute.coordinatorLayoutStyle = 2130837634;
		SocialManager.Resource.Attribute.customNavigationLayout = 2130837635;
		SocialManager.Resource.Attribute.defaultQueryHint = 2130837636;
		SocialManager.Resource.Attribute.dialogCornerRadius = 2130837638;
		SocialManager.Resource.Attribute.dialogPreferredPadding = 2130837639;
		SocialManager.Resource.Attribute.dialogTheme = 2130837640;
		SocialManager.Resource.Attribute.displayOptions = 2130837641;
		SocialManager.Resource.Attribute.divider = 2130837642;
		SocialManager.Resource.Attribute.dividerHorizontal = 2130837643;
		SocialManager.Resource.Attribute.dividerPadding = 2130837644;
		SocialManager.Resource.Attribute.dividerVertical = 2130837645;
		SocialManager.Resource.Attribute.drawableSize = 2130837646;
		SocialManager.Resource.Attribute.drawerArrowStyle = 2130837647;
		SocialManager.Resource.Attribute.dropdownListPreferredItemHeight = 2130837649;
		SocialManager.Resource.Attribute.dropDownListViewStyle = 2130837648;
		SocialManager.Resource.Attribute.editTextBackground = 2130837650;
		SocialManager.Resource.Attribute.editTextColor = 2130837651;
		SocialManager.Resource.Attribute.editTextStyle = 2130837652;
		SocialManager.Resource.Attribute.elevation = 2130837653;
		SocialManager.Resource.Attribute.expandActivityOverflowButtonDrawable = 2130837654;
		SocialManager.Resource.Attribute.firstBaselineToTopHeight = 2130837661;
		SocialManager.Resource.Attribute.font = 2130837662;
		SocialManager.Resource.Attribute.fontFamily = 2130837663;
		SocialManager.Resource.Attribute.fontProviderAuthority = 2130837664;
		SocialManager.Resource.Attribute.fontProviderCerts = 2130837665;
		SocialManager.Resource.Attribute.fontProviderFetchStrategy = 2130837666;
		SocialManager.Resource.Attribute.fontProviderFetchTimeout = 2130837667;
		SocialManager.Resource.Attribute.fontProviderPackage = 2130837668;
		SocialManager.Resource.Attribute.fontProviderQuery = 2130837669;
		SocialManager.Resource.Attribute.fontStyle = 2130837670;
		SocialManager.Resource.Attribute.fontVariationSettings = 2130837671;
		SocialManager.Resource.Attribute.fontWeight = 2130837672;
		SocialManager.Resource.Attribute.gapBetweenBars = 2130837673;
		SocialManager.Resource.Attribute.goIcon = 2130837674;
		SocialManager.Resource.Attribute.height = 2130837675;
		SocialManager.Resource.Attribute.hideOnContentScroll = 2130837676;
		SocialManager.Resource.Attribute.homeAsUpIndicator = 2130837679;
		SocialManager.Resource.Attribute.homeLayout = 2130837680;
		SocialManager.Resource.Attribute.icon = 2130837681;
		SocialManager.Resource.Attribute.iconifiedByDefault = 2130837684;
		SocialManager.Resource.Attribute.iconTint = 2130837682;
		SocialManager.Resource.Attribute.iconTintMode = 2130837683;
		SocialManager.Resource.Attribute.imageAspectRatio = 2130837685;
		SocialManager.Resource.Attribute.imageAspectRatioAdjust = 2130837686;
		SocialManager.Resource.Attribute.imageButtonStyle = 2130837687;
		SocialManager.Resource.Attribute.indeterminateProgressStyle = 2130837688;
		SocialManager.Resource.Attribute.initialActivityCount = 2130837689;
		SocialManager.Resource.Attribute.isLightTheme = 2130837690;
		SocialManager.Resource.Attribute.itemPadding = 2130837691;
		SocialManager.Resource.Attribute.keylines = 2130837693;
		SocialManager.Resource.Attribute.lastBaselineToBottomHeight = 2130837694;
		SocialManager.Resource.Attribute.layout = 2130837695;
		SocialManager.Resource.Attribute.layout_anchor = 2130837697;
		SocialManager.Resource.Attribute.layout_anchorGravity = 2130837698;
		SocialManager.Resource.Attribute.layout_behavior = 2130837699;
		SocialManager.Resource.Attribute.layout_dodgeInsetEdges = 2130837700;
		SocialManager.Resource.Attribute.layout_insetEdge = 2130837701;
		SocialManager.Resource.Attribute.layout_keyline = 2130837702;
		SocialManager.Resource.Attribute.lineHeight = 2130837703;
		SocialManager.Resource.Attribute.listChoiceBackgroundIndicator = 2130837704;
		SocialManager.Resource.Attribute.listDividerAlertDialog = 2130837705;
		SocialManager.Resource.Attribute.listItemLayout = 2130837706;
		SocialManager.Resource.Attribute.listLayout = 2130837707;
		SocialManager.Resource.Attribute.listMenuViewStyle = 2130837708;
		SocialManager.Resource.Attribute.listPopupWindowStyle = 2130837709;
		SocialManager.Resource.Attribute.listPreferredItemHeight = 2130837710;
		SocialManager.Resource.Attribute.listPreferredItemHeightLarge = 2130837711;
		SocialManager.Resource.Attribute.listPreferredItemHeightSmall = 2130837712;
		SocialManager.Resource.Attribute.listPreferredItemPaddingLeft = 2130837713;
		SocialManager.Resource.Attribute.listPreferredItemPaddingRight = 2130837714;
		SocialManager.Resource.Attribute.logo = 2130837715;
		SocialManager.Resource.Attribute.logoDescription = 2130837716;
		SocialManager.Resource.Attribute.maxButtonHeight = 2130837717;
		SocialManager.Resource.Attribute.measureWithLargestChild = 2130837718;
		SocialManager.Resource.Attribute.multiChoiceItemLayout = 2130837719;
		SocialManager.Resource.Attribute.navigationContentDescription = 2130837720;
		SocialManager.Resource.Attribute.navigationIcon = 2130837721;
		SocialManager.Resource.Attribute.navigationMode = 2130837722;
		SocialManager.Resource.Attribute.numericModifiers = 2130837723;
		SocialManager.Resource.Attribute.overlapAnchor = 2130837724;
		SocialManager.Resource.Attribute.paddingBottomNoButtons = 2130837725;
		SocialManager.Resource.Attribute.paddingEnd = 2130837726;
		SocialManager.Resource.Attribute.paddingStart = 2130837727;
		SocialManager.Resource.Attribute.paddingTopNoTitle = 2130837728;
		SocialManager.Resource.Attribute.panelBackground = 2130837729;
		SocialManager.Resource.Attribute.panelMenuListTheme = 2130837730;
		SocialManager.Resource.Attribute.panelMenuListWidth = 2130837731;
		SocialManager.Resource.Attribute.popupMenuStyle = 2130837735;
		SocialManager.Resource.Attribute.popupTheme = 2130837736;
		SocialManager.Resource.Attribute.popupWindowStyle = 2130837737;
		SocialManager.Resource.Attribute.preserveIconSpacing = 2130837738;
		SocialManager.Resource.Attribute.progressBarPadding = 2130837739;
		SocialManager.Resource.Attribute.progressBarStyle = 2130837740;
		SocialManager.Resource.Attribute.queryBackground = 2130837741;
		SocialManager.Resource.Attribute.queryHint = 2130837742;
		SocialManager.Resource.Attribute.radioButtonStyle = 2130837743;
		SocialManager.Resource.Attribute.ratingBarStyle = 2130837744;
		SocialManager.Resource.Attribute.ratingBarStyleIndicator = 2130837745;
		SocialManager.Resource.Attribute.ratingBarStyleSmall = 2130837746;
		SocialManager.Resource.Attribute.scopeUris = 2130837751;
		SocialManager.Resource.Attribute.searchHintIcon = 2130837757;
		SocialManager.Resource.Attribute.searchIcon = 2130837758;
		SocialManager.Resource.Attribute.searchViewStyle = 2130837759;
		SocialManager.Resource.Attribute.seekBarStyle = 2130837760;
		SocialManager.Resource.Attribute.selectableItemBackground = 2130837761;
		SocialManager.Resource.Attribute.selectableItemBackgroundBorderless = 2130837762;
		SocialManager.Resource.Attribute.showAsAction = 2130837763;
		SocialManager.Resource.Attribute.showDividers = 2130837764;
		SocialManager.Resource.Attribute.showText = 2130837765;
		SocialManager.Resource.Attribute.showTitle = 2130837766;
		SocialManager.Resource.Attribute.singleChoiceItemLayout = 2130837771;
		SocialManager.Resource.Attribute.spinBars = 2130837773;
		SocialManager.Resource.Attribute.spinnerDropDownItemStyle = 2130837774;
		SocialManager.Resource.Attribute.spinnerStyle = 2130837775;
		SocialManager.Resource.Attribute.splitTrack = 2130837776;
		SocialManager.Resource.Attribute.srcCompat = 2130837777;
		SocialManager.Resource.Attribute.state_above_anchor = 2130837779;
		SocialManager.Resource.Attribute.statusBarBackground = 2130837780;
		SocialManager.Resource.Attribute.subMenuArrow = 2130837781;
		SocialManager.Resource.Attribute.submitBackground = 2130837782;
		SocialManager.Resource.Attribute.subtitle = 2130837783;
		SocialManager.Resource.Attribute.subtitleTextAppearance = 2130837784;
		SocialManager.Resource.Attribute.subtitleTextColor = 2130837785;
		SocialManager.Resource.Attribute.subtitleTextStyle = 2130837786;
		SocialManager.Resource.Attribute.suggestionRowLayout = 2130837787;
		SocialManager.Resource.Attribute.switchMinWidth = 2130837789;
		SocialManager.Resource.Attribute.switchPadding = 2130837790;
		SocialManager.Resource.Attribute.switchStyle = 2130837791;
		SocialManager.Resource.Attribute.switchTextAppearance = 2130837792;
		SocialManager.Resource.Attribute.textAllCaps = 2130837793;
		SocialManager.Resource.Attribute.textAppearanceLargePopupMenu = 2130837794;
		SocialManager.Resource.Attribute.textAppearanceListItem = 2130837795;
		SocialManager.Resource.Attribute.textAppearanceListItemSecondary = 2130837796;
		SocialManager.Resource.Attribute.textAppearanceListItemSmall = 2130837797;
		SocialManager.Resource.Attribute.textAppearancePopupMenuHeader = 2130837798;
		SocialManager.Resource.Attribute.textAppearanceSearchResultSubtitle = 2130837799;
		SocialManager.Resource.Attribute.textAppearanceSearchResultTitle = 2130837800;
		SocialManager.Resource.Attribute.textAppearanceSmallPopupMenu = 2130837801;
		SocialManager.Resource.Attribute.textColorAlertDialogListItem = 2130837802;
		SocialManager.Resource.Attribute.textColorSearchUrl = 2130837803;
		SocialManager.Resource.Attribute.theme = 2130837804;
		SocialManager.Resource.Attribute.thickness = 2130837805;
		SocialManager.Resource.Attribute.thumbTextPadding = 2130837806;
		SocialManager.Resource.Attribute.thumbTint = 2130837807;
		SocialManager.Resource.Attribute.thumbTintMode = 2130837808;
		SocialManager.Resource.Attribute.tickMark = 2130837809;
		SocialManager.Resource.Attribute.tickMarkTint = 2130837810;
		SocialManager.Resource.Attribute.tickMarkTintMode = 2130837811;
		SocialManager.Resource.Attribute.tint = 2130837812;
		SocialManager.Resource.Attribute.tintMode = 2130837813;
		SocialManager.Resource.Attribute.title = 2130837814;
		SocialManager.Resource.Attribute.titleMargin = 2130837815;
		SocialManager.Resource.Attribute.titleMarginBottom = 2130837816;
		SocialManager.Resource.Attribute.titleMarginEnd = 2130837817;
		SocialManager.Resource.Attribute.titleMargins = 2130837820;
		SocialManager.Resource.Attribute.titleMarginStart = 2130837818;
		SocialManager.Resource.Attribute.titleMarginTop = 2130837819;
		SocialManager.Resource.Attribute.titleTextAppearance = 2130837821;
		SocialManager.Resource.Attribute.titleTextColor = 2130837822;
		SocialManager.Resource.Attribute.titleTextStyle = 2130837823;
		SocialManager.Resource.Attribute.toolbarNavigationButtonStyle = 2130837824;
		SocialManager.Resource.Attribute.toolbarStyle = 2130837825;
		SocialManager.Resource.Attribute.tooltipForegroundColor = 2130837826;
		SocialManager.Resource.Attribute.tooltipFrameBackground = 2130837827;
		SocialManager.Resource.Attribute.tooltipText = 2130837828;
		SocialManager.Resource.Attribute.track = 2130837830;
		SocialManager.Resource.Attribute.trackTint = 2130837831;
		SocialManager.Resource.Attribute.trackTintMode = 2130837832;
		SocialManager.Resource.Attribute.ttcIndex = 2130837833;
		SocialManager.Resource.Attribute.viewInflaterClass = 2130837837;
		SocialManager.Resource.Attribute.voiceIcon = 2130837838;
		SocialManager.Resource.Attribute.windowActionBar = 2130837839;
		SocialManager.Resource.Attribute.windowActionBarOverlay = 2130837840;
		SocialManager.Resource.Attribute.windowActionModeOverlay = 2130837841;
		SocialManager.Resource.Attribute.windowFixedHeightMajor = 2130837842;
		SocialManager.Resource.Attribute.windowFixedHeightMinor = 2130837843;
		SocialManager.Resource.Attribute.windowFixedWidthMajor = 2130837844;
		SocialManager.Resource.Attribute.windowFixedWidthMinor = 2130837845;
		SocialManager.Resource.Attribute.windowMinWidthMajor = 2130837846;
		SocialManager.Resource.Attribute.windowMinWidthMinor = 2130837847;
		SocialManager.Resource.Attribute.windowNoTitle = 2130837848;
		SocialManager.Resource.Boolean.abc_action_bar_embed_tabs = 2130903040;
		SocialManager.Resource.Boolean.abc_allow_stacked_button_bar = 2130903041;
		SocialManager.Resource.Boolean.abc_config_actionMenuItemAllCaps = 2130903042;
		SocialManager.Resource.Color.abc_background_cache_hint_selector_material_dark = 2130968576;
		SocialManager.Resource.Color.abc_background_cache_hint_selector_material_light = 2130968577;
		SocialManager.Resource.Color.abc_btn_colored_borderless_text_material = 2130968578;
		SocialManager.Resource.Color.abc_btn_colored_text_material = 2130968579;
		SocialManager.Resource.Color.abc_color_highlight_material = 2130968580;
		SocialManager.Resource.Color.abc_hint_foreground_material_dark = 2130968581;
		SocialManager.Resource.Color.abc_hint_foreground_material_light = 2130968582;
		SocialManager.Resource.Color.abc_input_method_navigation_guard = 2130968583;
		SocialManager.Resource.Color.abc_primary_text_disable_only_material_dark = 2130968584;
		SocialManager.Resource.Color.abc_primary_text_disable_only_material_light = 2130968585;
		SocialManager.Resource.Color.abc_primary_text_material_dark = 2130968586;
		SocialManager.Resource.Color.abc_primary_text_material_light = 2130968587;
		SocialManager.Resource.Color.abc_search_url_text = 2130968588;
		SocialManager.Resource.Color.abc_search_url_text_normal = 2130968589;
		SocialManager.Resource.Color.abc_search_url_text_pressed = 2130968590;
		SocialManager.Resource.Color.abc_search_url_text_selected = 2130968591;
		SocialManager.Resource.Color.abc_secondary_text_material_dark = 2130968592;
		SocialManager.Resource.Color.abc_secondary_text_material_light = 2130968593;
		SocialManager.Resource.Color.abc_tint_btn_checkable = 2130968594;
		SocialManager.Resource.Color.abc_tint_default = 2130968595;
		SocialManager.Resource.Color.abc_tint_edittext = 2130968596;
		SocialManager.Resource.Color.abc_tint_seek_thumb = 2130968597;
		SocialManager.Resource.Color.abc_tint_spinner = 2130968598;
		SocialManager.Resource.Color.abc_tint_switch_track = 2130968599;
		SocialManager.Resource.Color.accent_material_dark = 2130968600;
		SocialManager.Resource.Color.accent_material_light = 2130968601;
		SocialManager.Resource.Color.background_floating_material_dark = 2130968602;
		SocialManager.Resource.Color.background_floating_material_light = 2130968603;
		SocialManager.Resource.Color.background_material_dark = 2130968604;
		SocialManager.Resource.Color.background_material_light = 2130968605;
		SocialManager.Resource.Color.bright_foreground_disabled_material_dark = 2130968606;
		SocialManager.Resource.Color.bright_foreground_disabled_material_light = 2130968607;
		SocialManager.Resource.Color.bright_foreground_inverse_material_dark = 2130968608;
		SocialManager.Resource.Color.bright_foreground_inverse_material_light = 2130968609;
		SocialManager.Resource.Color.bright_foreground_material_dark = 2130968610;
		SocialManager.Resource.Color.bright_foreground_material_light = 2130968611;
		SocialManager.Resource.Color.browser_actions_bg_grey = 2130968612;
		SocialManager.Resource.Color.browser_actions_divider_color = 2130968613;
		SocialManager.Resource.Color.browser_actions_text_color = 2130968614;
		SocialManager.Resource.Color.browser_actions_title_color = 2130968615;
		SocialManager.Resource.Color.button_material_dark = 2130968616;
		SocialManager.Resource.Color.button_material_light = 2130968617;
		SocialManager.Resource.Color.cardview_dark_background = 2130968618;
		SocialManager.Resource.Color.cardview_light_background = 2130968619;
		SocialManager.Resource.Color.cardview_shadow_end_color = 2130968620;
		SocialManager.Resource.Color.cardview_shadow_start_color = 2130968621;
		SocialManager.Resource.Color.common_google_signin_btn_text_dark = 2130968639;
		SocialManager.Resource.Color.common_google_signin_btn_text_dark_default = 2130968640;
		SocialManager.Resource.Color.common_google_signin_btn_text_dark_disabled = 2130968641;
		SocialManager.Resource.Color.common_google_signin_btn_text_dark_focused = 2130968642;
		SocialManager.Resource.Color.common_google_signin_btn_text_dark_pressed = 2130968643;
		SocialManager.Resource.Color.common_google_signin_btn_text_light = 2130968644;
		SocialManager.Resource.Color.common_google_signin_btn_text_light_default = 2130968645;
		SocialManager.Resource.Color.common_google_signin_btn_text_light_disabled = 2130968646;
		SocialManager.Resource.Color.common_google_signin_btn_text_light_focused = 2130968647;
		SocialManager.Resource.Color.common_google_signin_btn_text_light_pressed = 2130968648;
		SocialManager.Resource.Color.common_google_signin_btn_tint = 2130968649;
		SocialManager.Resource.Color.com_facebook_blue = 2130968622;
		SocialManager.Resource.Color.com_facebook_button_background_color = 2130968623;
		SocialManager.Resource.Color.com_facebook_button_background_color_disabled = 2130968624;
		SocialManager.Resource.Color.com_facebook_button_background_color_pressed = 2130968625;
		SocialManager.Resource.Color.com_facebook_button_send_background_color = 2130968626;
		SocialManager.Resource.Color.com_facebook_button_send_background_color_pressed = 2130968627;
		SocialManager.Resource.Color.com_facebook_button_text_color = 2130968628;
		SocialManager.Resource.Color.com_facebook_device_auth_text = 2130968629;
		SocialManager.Resource.Color.com_facebook_likeboxcountview_border_color = 2130968630;
		SocialManager.Resource.Color.com_facebook_likeboxcountview_text_color = 2130968631;
		SocialManager.Resource.Color.com_facebook_likeview_text_color = 2130968632;
		SocialManager.Resource.Color.com_facebook_messenger_blue = 2130968633;
		SocialManager.Resource.Color.com_facebook_send_button_text_color = 2130968637;
		SocialManager.Resource.Color.com_smart_login_code = 2130968638;
		SocialManager.Resource.Color.dim_foreground_disabled_material_dark = 2130968650;
		SocialManager.Resource.Color.dim_foreground_disabled_material_light = 2130968651;
		SocialManager.Resource.Color.dim_foreground_material_dark = 2130968652;
		SocialManager.Resource.Color.dim_foreground_material_light = 2130968653;
		SocialManager.Resource.Color.error_color_material_dark = 2130968654;
		SocialManager.Resource.Color.error_color_material_light = 2130968655;
		SocialManager.Resource.Color.foreground_material_dark = 2130968658;
		SocialManager.Resource.Color.foreground_material_light = 2130968659;
		SocialManager.Resource.Color.highlighted_text_material_dark = 2130968660;
		SocialManager.Resource.Color.highlighted_text_material_light = 2130968661;
		SocialManager.Resource.Color.material_blue_grey_800 = 2130968672;
		SocialManager.Resource.Color.material_blue_grey_900 = 2130968673;
		SocialManager.Resource.Color.material_blue_grey_950 = 2130968674;
		SocialManager.Resource.Color.material_deep_teal_200 = 2130968675;
		SocialManager.Resource.Color.material_deep_teal_500 = 2130968676;
		SocialManager.Resource.Color.material_grey_100 = 2130968677;
		SocialManager.Resource.Color.material_grey_300 = 2130968678;
		SocialManager.Resource.Color.material_grey_50 = 2130968679;
		SocialManager.Resource.Color.material_grey_600 = 2130968680;
		SocialManager.Resource.Color.material_grey_800 = 2130968681;
		SocialManager.Resource.Color.material_grey_850 = 2130968682;
		SocialManager.Resource.Color.material_grey_900 = 2130968683;
		SocialManager.Resource.Color.notification_action_color_filter = 2130968684;
		SocialManager.Resource.Color.notification_icon_bg_color = 2130968685;
		SocialManager.Resource.Color.notification_material_background_media_default_color = 2130968686;
		SocialManager.Resource.Color.primary_dark_material_dark = 2130968687;
		SocialManager.Resource.Color.primary_dark_material_light = 2130968688;
		SocialManager.Resource.Color.primary_material_dark = 2130968689;
		SocialManager.Resource.Color.primary_material_light = 2130968690;
		SocialManager.Resource.Color.primary_text_default_material_dark = 2130968691;
		SocialManager.Resource.Color.primary_text_default_material_light = 2130968692;
		SocialManager.Resource.Color.primary_text_disabled_material_dark = 2130968693;
		SocialManager.Resource.Color.primary_text_disabled_material_light = 2130968694;
		SocialManager.Resource.Color.ripple_material_dark = 2130968695;
		SocialManager.Resource.Color.ripple_material_light = 2130968696;
		SocialManager.Resource.Color.secondary_text_default_material_dark = 2130968697;
		SocialManager.Resource.Color.secondary_text_default_material_light = 2130968698;
		SocialManager.Resource.Color.secondary_text_disabled_material_dark = 2130968699;
		SocialManager.Resource.Color.secondary_text_disabled_material_light = 2130968700;
		SocialManager.Resource.Color.switch_thumb_disabled_material_dark = 2130968701;
		SocialManager.Resource.Color.switch_thumb_disabled_material_light = 2130968702;
		SocialManager.Resource.Color.switch_thumb_material_dark = 2130968703;
		SocialManager.Resource.Color.switch_thumb_material_light = 2130968704;
		SocialManager.Resource.Color.switch_thumb_normal_material_dark = 2130968705;
		SocialManager.Resource.Color.switch_thumb_normal_material_light = 2130968706;
		SocialManager.Resource.Color.tooltip_background_dark = 2130968707;
		SocialManager.Resource.Color.tooltip_background_light = 2130968708;
		SocialManager.Resource.Dimension.abc_action_bar_content_inset_material = 2131034112;
		SocialManager.Resource.Dimension.abc_action_bar_content_inset_with_nav = 2131034113;
		SocialManager.Resource.Dimension.abc_action_bar_default_height_material = 2131034114;
		SocialManager.Resource.Dimension.abc_action_bar_default_padding_end_material = 2131034115;
		SocialManager.Resource.Dimension.abc_action_bar_default_padding_start_material = 2131034116;
		SocialManager.Resource.Dimension.abc_action_bar_elevation_material = 2131034117;
		SocialManager.Resource.Dimension.abc_action_bar_icon_vertical_padding_material = 2131034118;
		SocialManager.Resource.Dimension.abc_action_bar_overflow_padding_end_material = 2131034119;
		SocialManager.Resource.Dimension.abc_action_bar_overflow_padding_start_material = 2131034120;
		SocialManager.Resource.Dimension.abc_action_bar_stacked_max_height = 2131034121;
		SocialManager.Resource.Dimension.abc_action_bar_stacked_tab_max_width = 2131034122;
		SocialManager.Resource.Dimension.abc_action_bar_subtitle_bottom_margin_material = 2131034123;
		SocialManager.Resource.Dimension.abc_action_bar_subtitle_top_margin_material = 2131034124;
		SocialManager.Resource.Dimension.abc_action_button_min_height_material = 2131034125;
		SocialManager.Resource.Dimension.abc_action_button_min_width_material = 2131034126;
		SocialManager.Resource.Dimension.abc_action_button_min_width_overflow_material = 2131034127;
		SocialManager.Resource.Dimension.abc_alert_dialog_button_bar_height = 2131034128;
		SocialManager.Resource.Dimension.abc_alert_dialog_button_dimen = 2131034129;
		SocialManager.Resource.Dimension.abc_button_inset_horizontal_material = 2131034130;
		SocialManager.Resource.Dimension.abc_button_inset_vertical_material = 2131034131;
		SocialManager.Resource.Dimension.abc_button_padding_horizontal_material = 2131034132;
		SocialManager.Resource.Dimension.abc_button_padding_vertical_material = 2131034133;
		SocialManager.Resource.Dimension.abc_cascading_menus_min_smallest_width = 2131034134;
		SocialManager.Resource.Dimension.abc_config_prefDialogWidth = 2131034135;
		SocialManager.Resource.Dimension.abc_control_corner_material = 2131034136;
		SocialManager.Resource.Dimension.abc_control_inset_material = 2131034137;
		SocialManager.Resource.Dimension.abc_control_padding_material = 2131034138;
		SocialManager.Resource.Dimension.abc_dialog_corner_radius_material = 2131034139;
		SocialManager.Resource.Dimension.abc_dialog_fixed_height_major = 2131034140;
		SocialManager.Resource.Dimension.abc_dialog_fixed_height_minor = 2131034141;
		SocialManager.Resource.Dimension.abc_dialog_fixed_width_major = 2131034142;
		SocialManager.Resource.Dimension.abc_dialog_fixed_width_minor = 2131034143;
		SocialManager.Resource.Dimension.abc_dialog_list_padding_bottom_no_buttons = 2131034144;
		SocialManager.Resource.Dimension.abc_dialog_list_padding_top_no_title = 2131034145;
		SocialManager.Resource.Dimension.abc_dialog_min_width_major = 2131034146;
		SocialManager.Resource.Dimension.abc_dialog_min_width_minor = 2131034147;
		SocialManager.Resource.Dimension.abc_dialog_padding_material = 2131034148;
		SocialManager.Resource.Dimension.abc_dialog_padding_top_material = 2131034149;
		SocialManager.Resource.Dimension.abc_dialog_title_divider_material = 2131034150;
		SocialManager.Resource.Dimension.abc_disabled_alpha_material_dark = 2131034151;
		SocialManager.Resource.Dimension.abc_disabled_alpha_material_light = 2131034152;
		SocialManager.Resource.Dimension.abc_dropdownitem_icon_width = 2131034153;
		SocialManager.Resource.Dimension.abc_dropdownitem_text_padding_left = 2131034154;
		SocialManager.Resource.Dimension.abc_dropdownitem_text_padding_right = 2131034155;
		SocialManager.Resource.Dimension.abc_edit_text_inset_bottom_material = 2131034156;
		SocialManager.Resource.Dimension.abc_edit_text_inset_horizontal_material = 2131034157;
		SocialManager.Resource.Dimension.abc_edit_text_inset_top_material = 2131034158;
		SocialManager.Resource.Dimension.abc_floating_window_z = 2131034159;
		SocialManager.Resource.Dimension.abc_list_item_padding_horizontal_material = 2131034160;
		SocialManager.Resource.Dimension.abc_panel_menu_list_width = 2131034161;
		SocialManager.Resource.Dimension.abc_progress_bar_height_material = 2131034162;
		SocialManager.Resource.Dimension.abc_search_view_preferred_height = 2131034163;
		SocialManager.Resource.Dimension.abc_search_view_preferred_width = 2131034164;
		SocialManager.Resource.Dimension.abc_seekbar_track_background_height_material = 2131034165;
		SocialManager.Resource.Dimension.abc_seekbar_track_progress_height_material = 2131034166;
		SocialManager.Resource.Dimension.abc_select_dialog_padding_start_material = 2131034167;
		SocialManager.Resource.Dimension.abc_switch_padding = 2131034168;
		SocialManager.Resource.Dimension.abc_text_size_body_1_material = 2131034169;
		SocialManager.Resource.Dimension.abc_text_size_body_2_material = 2131034170;
		SocialManager.Resource.Dimension.abc_text_size_button_material = 2131034171;
		SocialManager.Resource.Dimension.abc_text_size_caption_material = 2131034172;
		SocialManager.Resource.Dimension.abc_text_size_display_1_material = 2131034173;
		SocialManager.Resource.Dimension.abc_text_size_display_2_material = 2131034174;
		SocialManager.Resource.Dimension.abc_text_size_display_3_material = 2131034175;
		SocialManager.Resource.Dimension.abc_text_size_display_4_material = 2131034176;
		SocialManager.Resource.Dimension.abc_text_size_headline_material = 2131034177;
		SocialManager.Resource.Dimension.abc_text_size_large_material = 2131034178;
		SocialManager.Resource.Dimension.abc_text_size_medium_material = 2131034179;
		SocialManager.Resource.Dimension.abc_text_size_menu_header_material = 2131034180;
		SocialManager.Resource.Dimension.abc_text_size_menu_material = 2131034181;
		SocialManager.Resource.Dimension.abc_text_size_small_material = 2131034182;
		SocialManager.Resource.Dimension.abc_text_size_subhead_material = 2131034183;
		SocialManager.Resource.Dimension.abc_text_size_subtitle_material_toolbar = 2131034184;
		SocialManager.Resource.Dimension.abc_text_size_title_material = 2131034185;
		SocialManager.Resource.Dimension.abc_text_size_title_material_toolbar = 2131034186;
		SocialManager.Resource.Dimension.browser_actions_context_menu_max_width = 2131034187;
		SocialManager.Resource.Dimension.browser_actions_context_menu_min_padding = 2131034188;
		SocialManager.Resource.Dimension.cardview_compat_inset_shadow = 2131034189;
		SocialManager.Resource.Dimension.cardview_default_elevation = 2131034190;
		SocialManager.Resource.Dimension.cardview_default_radius = 2131034191;
		SocialManager.Resource.Dimension.compat_button_inset_horizontal_material = 2131034208;
		SocialManager.Resource.Dimension.compat_button_inset_vertical_material = 2131034209;
		SocialManager.Resource.Dimension.compat_button_padding_horizontal_material = 2131034210;
		SocialManager.Resource.Dimension.compat_button_padding_vertical_material = 2131034211;
		SocialManager.Resource.Dimension.compat_control_corner_material = 2131034212;
		SocialManager.Resource.Dimension.compat_notification_large_icon_max_height = 2131034213;
		SocialManager.Resource.Dimension.compat_notification_large_icon_max_width = 2131034214;
		SocialManager.Resource.Dimension.com_facebook_auth_dialog_corner_radius = 2131034192;
		SocialManager.Resource.Dimension.com_facebook_auth_dialog_corner_radius_oversized = 2131034193;
		SocialManager.Resource.Dimension.com_facebook_button_corner_radius = 2131034194;
		SocialManager.Resource.Dimension.com_facebook_button_login_corner_radius = 2131034195;
		SocialManager.Resource.Dimension.com_facebook_likeboxcountview_border_radius = 2131034196;
		SocialManager.Resource.Dimension.com_facebook_likeboxcountview_border_width = 2131034197;
		SocialManager.Resource.Dimension.com_facebook_likeboxcountview_caret_height = 2131034198;
		SocialManager.Resource.Dimension.com_facebook_likeboxcountview_caret_width = 2131034199;
		SocialManager.Resource.Dimension.com_facebook_likeboxcountview_text_padding = 2131034200;
		SocialManager.Resource.Dimension.com_facebook_likeboxcountview_text_size = 2131034201;
		SocialManager.Resource.Dimension.com_facebook_likeview_edge_padding = 2131034202;
		SocialManager.Resource.Dimension.com_facebook_likeview_internal_padding = 2131034203;
		SocialManager.Resource.Dimension.com_facebook_likeview_text_size = 2131034204;
		SocialManager.Resource.Dimension.com_facebook_profilepictureview_preset_size_large = 2131034205;
		SocialManager.Resource.Dimension.com_facebook_profilepictureview_preset_size_normal = 2131034206;
		SocialManager.Resource.Dimension.com_facebook_profilepictureview_preset_size_small = 2131034207;
		SocialManager.Resource.Dimension.disabled_alpha_material_dark = 2131034215;
		SocialManager.Resource.Dimension.disabled_alpha_material_light = 2131034216;
		SocialManager.Resource.Dimension.highlight_alpha_material_colored = 2131034222;
		SocialManager.Resource.Dimension.highlight_alpha_material_dark = 2131034223;
		SocialManager.Resource.Dimension.highlight_alpha_material_light = 2131034224;
		SocialManager.Resource.Dimension.hint_alpha_material_dark = 2131034225;
		SocialManager.Resource.Dimension.hint_alpha_material_light = 2131034226;
		SocialManager.Resource.Dimension.hint_pressed_alpha_material_dark = 2131034227;
		SocialManager.Resource.Dimension.hint_pressed_alpha_material_light = 2131034228;
		SocialManager.Resource.Dimension.notification_action_icon_size = 2131034232;
		SocialManager.Resource.Dimension.notification_action_text_size = 2131034233;
		SocialManager.Resource.Dimension.notification_big_circle_margin = 2131034234;
		SocialManager.Resource.Dimension.notification_content_margin_start = 2131034235;
		SocialManager.Resource.Dimension.notification_large_icon_height = 2131034236;
		SocialManager.Resource.Dimension.notification_large_icon_width = 2131034237;
		SocialManager.Resource.Dimension.notification_main_column_padding_top = 2131034238;
		SocialManager.Resource.Dimension.notification_media_narrow_margin = 2131034239;
		SocialManager.Resource.Dimension.notification_right_icon_size = 2131034240;
		SocialManager.Resource.Dimension.notification_right_side_padding_top = 2131034241;
		SocialManager.Resource.Dimension.notification_small_icon_background_padding = 2131034242;
		SocialManager.Resource.Dimension.notification_small_icon_size_as_large = 2131034243;
		SocialManager.Resource.Dimension.notification_subtext_size = 2131034244;
		SocialManager.Resource.Dimension.notification_top_pad = 2131034245;
		SocialManager.Resource.Dimension.notification_top_pad_large_text = 2131034246;
		SocialManager.Resource.Dimension.subtitle_corner_radius = 2131034247;
		SocialManager.Resource.Dimension.subtitle_outline_width = 2131034248;
		SocialManager.Resource.Dimension.subtitle_shadow_offset = 2131034249;
		SocialManager.Resource.Dimension.subtitle_shadow_radius = 2131034250;
		SocialManager.Resource.Dimension.tooltip_corner_radius = 2131034251;
		SocialManager.Resource.Dimension.tooltip_horizontal_padding = 2131034252;
		SocialManager.Resource.Dimension.tooltip_margin = 2131034253;
		SocialManager.Resource.Dimension.tooltip_precise_anchor_extra_offset = 2131034254;
		SocialManager.Resource.Dimension.tooltip_precise_anchor_threshold = 2131034255;
		SocialManager.Resource.Dimension.tooltip_vertical_padding = 2131034256;
		SocialManager.Resource.Dimension.tooltip_y_offset_non_touch = 2131034257;
		SocialManager.Resource.Dimension.tooltip_y_offset_touch = 2131034258;
		SocialManager.Resource.Drawable.abc_ab_share_pack_mtrl_alpha = 2131099648;
		SocialManager.Resource.Drawable.abc_action_bar_item_background_material = 2131099649;
		SocialManager.Resource.Drawable.abc_btn_borderless_material = 2131099650;
		SocialManager.Resource.Drawable.abc_btn_check_material = 2131099651;
		SocialManager.Resource.Drawable.abc_btn_check_to_on_mtrl_000 = 2131099652;
		SocialManager.Resource.Drawable.abc_btn_check_to_on_mtrl_015 = 2131099653;
		SocialManager.Resource.Drawable.abc_btn_colored_material = 2131099654;
		SocialManager.Resource.Drawable.abc_btn_default_mtrl_shape = 2131099655;
		SocialManager.Resource.Drawable.abc_btn_radio_material = 2131099656;
		SocialManager.Resource.Drawable.abc_btn_radio_to_on_mtrl_000 = 2131099657;
		SocialManager.Resource.Drawable.abc_btn_radio_to_on_mtrl_015 = 2131099658;
		SocialManager.Resource.Drawable.abc_btn_switch_to_on_mtrl_00001 = 2131099659;
		SocialManager.Resource.Drawable.abc_btn_switch_to_on_mtrl_00012 = 2131099660;
		SocialManager.Resource.Drawable.abc_cab_background_internal_bg = 2131099661;
		SocialManager.Resource.Drawable.abc_cab_background_top_material = 2131099662;
		SocialManager.Resource.Drawable.abc_cab_background_top_mtrl_alpha = 2131099663;
		SocialManager.Resource.Drawable.abc_control_background_material = 2131099664;
		SocialManager.Resource.Drawable.abc_dialog_material_background = 2131099665;
		SocialManager.Resource.Drawable.abc_edit_text_material = 2131099666;
		SocialManager.Resource.Drawable.abc_ic_ab_back_material = 2131099667;
		SocialManager.Resource.Drawable.abc_ic_arrow_drop_right_black_24dp = 2131099668;
		SocialManager.Resource.Drawable.abc_ic_clear_material = 2131099669;
		SocialManager.Resource.Drawable.abc_ic_commit_search_api_mtrl_alpha = 2131099670;
		SocialManager.Resource.Drawable.abc_ic_go_search_api_material = 2131099671;
		SocialManager.Resource.Drawable.abc_ic_menu_copy_mtrl_am_alpha = 2131099672;
		SocialManager.Resource.Drawable.abc_ic_menu_cut_mtrl_alpha = 2131099673;
		SocialManager.Resource.Drawable.abc_ic_menu_overflow_material = 2131099674;
		SocialManager.Resource.Drawable.abc_ic_menu_paste_mtrl_am_alpha = 2131099675;
		SocialManager.Resource.Drawable.abc_ic_menu_selectall_mtrl_alpha = 2131099676;
		SocialManager.Resource.Drawable.abc_ic_menu_share_mtrl_alpha = 2131099677;
		SocialManager.Resource.Drawable.abc_ic_search_api_material = 2131099678;
		SocialManager.Resource.Drawable.abc_ic_star_black_16dp = 2131099679;
		SocialManager.Resource.Drawable.abc_ic_star_black_36dp = 2131099680;
		SocialManager.Resource.Drawable.abc_ic_star_black_48dp = 2131099681;
		SocialManager.Resource.Drawable.abc_ic_star_half_black_16dp = 2131099682;
		SocialManager.Resource.Drawable.abc_ic_star_half_black_36dp = 2131099683;
		SocialManager.Resource.Drawable.abc_ic_star_half_black_48dp = 2131099684;
		SocialManager.Resource.Drawable.abc_ic_voice_search_api_material = 2131099685;
		SocialManager.Resource.Drawable.abc_item_background_holo_dark = 2131099686;
		SocialManager.Resource.Drawable.abc_item_background_holo_light = 2131099687;
		SocialManager.Resource.Drawable.abc_list_divider_material = 2131099688;
		SocialManager.Resource.Drawable.abc_list_divider_mtrl_alpha = 2131099689;
		SocialManager.Resource.Drawable.abc_list_focused_holo = 2131099690;
		SocialManager.Resource.Drawable.abc_list_longpressed_holo = 2131099691;
		SocialManager.Resource.Drawable.abc_list_pressed_holo_dark = 2131099692;
		SocialManager.Resource.Drawable.abc_list_pressed_holo_light = 2131099693;
		SocialManager.Resource.Drawable.abc_list_selector_background_transition_holo_dark = 2131099694;
		SocialManager.Resource.Drawable.abc_list_selector_background_transition_holo_light = 2131099695;
		SocialManager.Resource.Drawable.abc_list_selector_disabled_holo_dark = 2131099696;
		SocialManager.Resource.Drawable.abc_list_selector_disabled_holo_light = 2131099697;
		SocialManager.Resource.Drawable.abc_list_selector_holo_dark = 2131099698;
		SocialManager.Resource.Drawable.abc_list_selector_holo_light = 2131099699;
		SocialManager.Resource.Drawable.abc_menu_hardkey_panel_mtrl_mult = 2131099700;
		SocialManager.Resource.Drawable.abc_popup_background_mtrl_mult = 2131099701;
		SocialManager.Resource.Drawable.abc_ratingbar_indicator_material = 2131099702;
		SocialManager.Resource.Drawable.abc_ratingbar_material = 2131099703;
		SocialManager.Resource.Drawable.abc_ratingbar_small_material = 2131099704;
		SocialManager.Resource.Drawable.abc_scrubber_control_off_mtrl_alpha = 2131099705;
		SocialManager.Resource.Drawable.abc_scrubber_control_to_pressed_mtrl_000 = 2131099706;
		SocialManager.Resource.Drawable.abc_scrubber_control_to_pressed_mtrl_005 = 2131099707;
		SocialManager.Resource.Drawable.abc_scrubber_primary_mtrl_alpha = 2131099708;
		SocialManager.Resource.Drawable.abc_scrubber_track_mtrl_alpha = 2131099709;
		SocialManager.Resource.Drawable.abc_seekbar_thumb_material = 2131099710;
		SocialManager.Resource.Drawable.abc_seekbar_tick_mark_material = 2131099711;
		SocialManager.Resource.Drawable.abc_seekbar_track_material = 2131099712;
		SocialManager.Resource.Drawable.abc_spinner_mtrl_am_alpha = 2131099713;
		SocialManager.Resource.Drawable.abc_spinner_textfield_background_material = 2131099714;
		SocialManager.Resource.Drawable.abc_switch_thumb_material = 2131099715;
		SocialManager.Resource.Drawable.abc_switch_track_mtrl_alpha = 2131099716;
		SocialManager.Resource.Drawable.abc_tab_indicator_material = 2131099717;
		SocialManager.Resource.Drawable.abc_tab_indicator_mtrl_alpha = 2131099718;
		SocialManager.Resource.Drawable.abc_textfield_activated_mtrl_alpha = 2131099726;
		SocialManager.Resource.Drawable.abc_textfield_default_mtrl_alpha = 2131099727;
		SocialManager.Resource.Drawable.abc_textfield_search_activated_mtrl_alpha = 2131099728;
		SocialManager.Resource.Drawable.abc_textfield_search_default_mtrl_alpha = 2131099729;
		SocialManager.Resource.Drawable.abc_textfield_search_material = 2131099730;
		SocialManager.Resource.Drawable.abc_text_cursor_material = 2131099719;
		SocialManager.Resource.Drawable.abc_text_select_handle_left_mtrl_dark = 2131099720;
		SocialManager.Resource.Drawable.abc_text_select_handle_left_mtrl_light = 2131099721;
		SocialManager.Resource.Drawable.abc_text_select_handle_middle_mtrl_dark = 2131099722;
		SocialManager.Resource.Drawable.abc_text_select_handle_middle_mtrl_light = 2131099723;
		SocialManager.Resource.Drawable.abc_text_select_handle_right_mtrl_dark = 2131099724;
		SocialManager.Resource.Drawable.abc_text_select_handle_right_mtrl_light = 2131099725;
		SocialManager.Resource.Drawable.abc_vector_test = 2131099731;
		SocialManager.Resource.Drawable.common_full_open_on_phone = 2131099756;
		SocialManager.Resource.Drawable.common_google_signin_btn_icon_dark = 2131099757;
		SocialManager.Resource.Drawable.common_google_signin_btn_icon_dark_focused = 2131099758;
		SocialManager.Resource.Drawable.common_google_signin_btn_icon_dark_normal = 2131099759;
		SocialManager.Resource.Drawable.common_google_signin_btn_icon_dark_normal_background = 2131099760;
		SocialManager.Resource.Drawable.common_google_signin_btn_icon_disabled = 2131099761;
		SocialManager.Resource.Drawable.common_google_signin_btn_icon_light = 2131099762;
		SocialManager.Resource.Drawable.common_google_signin_btn_icon_light_focused = 2131099763;
		SocialManager.Resource.Drawable.common_google_signin_btn_icon_light_normal = 2131099764;
		SocialManager.Resource.Drawable.common_google_signin_btn_icon_light_normal_background = 2131099765;
		SocialManager.Resource.Drawable.common_google_signin_btn_text_dark = 2131099766;
		SocialManager.Resource.Drawable.common_google_signin_btn_text_dark_focused = 2131099767;
		SocialManager.Resource.Drawable.common_google_signin_btn_text_dark_normal = 2131099768;
		SocialManager.Resource.Drawable.common_google_signin_btn_text_dark_normal_background = 2131099769;
		SocialManager.Resource.Drawable.common_google_signin_btn_text_disabled = 2131099770;
		SocialManager.Resource.Drawable.common_google_signin_btn_text_light = 2131099771;
		SocialManager.Resource.Drawable.common_google_signin_btn_text_light_focused = 2131099772;
		SocialManager.Resource.Drawable.common_google_signin_btn_text_light_normal = 2131099773;
		SocialManager.Resource.Drawable.common_google_signin_btn_text_light_normal_background = 2131099774;
		SocialManager.Resource.Drawable.com_facebook_auth_dialog_background = 2131099733;
		SocialManager.Resource.Drawable.com_facebook_auth_dialog_cancel_background = 2131099734;
		SocialManager.Resource.Drawable.com_facebook_auth_dialog_header_background = 2131099735;
		SocialManager.Resource.Drawable.com_facebook_button_background = 2131099736;
		SocialManager.Resource.Drawable.com_facebook_button_icon = 2131099737;
		SocialManager.Resource.Drawable.com_facebook_button_like_background = 2131099738;
		SocialManager.Resource.Drawable.com_facebook_button_like_icon_selected = 2131099739;
		SocialManager.Resource.Drawable.com_facebook_button_send_background = 2131099740;
		SocialManager.Resource.Drawable.com_facebook_button_send_icon_blue = 2131099741;
		SocialManager.Resource.Drawable.com_facebook_button_send_icon_white = 2131099742;
		SocialManager.Resource.Drawable.com_facebook_close = 2131099743;
		SocialManager.Resource.Drawable.com_facebook_favicon_blue = 2131099744;
		SocialManager.Resource.Drawable.com_facebook_profile_picture_blank_portrait = 2131099745;
		SocialManager.Resource.Drawable.com_facebook_profile_picture_blank_square = 2131099746;
		SocialManager.Resource.Drawable.com_facebook_send_button_icon = 2131099747;
		SocialManager.Resource.Drawable.com_facebook_tooltip_black_background = 2131099748;
		SocialManager.Resource.Drawable.com_facebook_tooltip_black_bottomnub = 2131099749;
		SocialManager.Resource.Drawable.com_facebook_tooltip_black_topnub = 2131099750;
		SocialManager.Resource.Drawable.com_facebook_tooltip_black_xout = 2131099751;
		SocialManager.Resource.Drawable.com_facebook_tooltip_blue_background = 2131099752;
		SocialManager.Resource.Drawable.com_facebook_tooltip_blue_bottomnub = 2131099753;
		SocialManager.Resource.Drawable.com_facebook_tooltip_blue_topnub = 2131099754;
		SocialManager.Resource.Drawable.com_facebook_tooltip_blue_xout = 2131099755;
		SocialManager.Resource.Drawable.googleg_disabled_color_18 = 2131099803;
		SocialManager.Resource.Drawable.googleg_standard_color_18 = 2131099804;
		SocialManager.Resource.Drawable.messenger_bubble_large_blue = 2131099809;
		SocialManager.Resource.Drawable.messenger_bubble_large_white = 2131099810;
		SocialManager.Resource.Drawable.messenger_bubble_small_blue = 2131099811;
		SocialManager.Resource.Drawable.messenger_bubble_small_white = 2131099812;
		SocialManager.Resource.Drawable.messenger_button_blue_bg_round = 2131099813;
		SocialManager.Resource.Drawable.messenger_button_blue_bg_selector = 2131099814;
		SocialManager.Resource.Drawable.messenger_button_send_round_shadow = 2131099815;
		SocialManager.Resource.Drawable.messenger_button_white_bg_round = 2131099816;
		SocialManager.Resource.Drawable.messenger_button_white_bg_selector = 2131099817;
		SocialManager.Resource.Drawable.notification_action_background = 2131099818;
		SocialManager.Resource.Drawable.notification_bg = 2131099819;
		SocialManager.Resource.Drawable.notification_bg_low = 2131099820;
		SocialManager.Resource.Drawable.notification_bg_low_normal = 2131099821;
		SocialManager.Resource.Drawable.notification_bg_low_pressed = 2131099822;
		SocialManager.Resource.Drawable.notification_bg_normal = 2131099823;
		SocialManager.Resource.Drawable.notification_bg_normal_pressed = 2131099824;
		SocialManager.Resource.Drawable.notification_icon_background = 2131099825;
		SocialManager.Resource.Drawable.notification_template_icon_bg = 2131099826;
		SocialManager.Resource.Drawable.notification_template_icon_low_bg = 2131099827;
		SocialManager.Resource.Drawable.notification_tile_bg = 2131099828;
		SocialManager.Resource.Drawable.notify_panel_notification_icon_bg = 2131099829;
		SocialManager.Resource.Drawable.tooltip_frame_dark = 2131099830;
		SocialManager.Resource.Drawable.tooltip_frame_light = 2131099831;
		SocialManager.Resource.Id.action0 = 2131165193;
		SocialManager.Resource.Id.actions = 2131165211;
		SocialManager.Resource.Id.action_bar = 2131165194;
		SocialManager.Resource.Id.action_bar_activity_content = 2131165195;
		SocialManager.Resource.Id.action_bar_container = 2131165196;
		SocialManager.Resource.Id.action_bar_root = 2131165197;
		SocialManager.Resource.Id.action_bar_spinner = 2131165198;
		SocialManager.Resource.Id.action_bar_subtitle = 2131165199;
		SocialManager.Resource.Id.action_bar_title = 2131165200;
		SocialManager.Resource.Id.action_container = 2131165201;
		SocialManager.Resource.Id.action_context_bar = 2131165202;
		SocialManager.Resource.Id.action_divider = 2131165203;
		SocialManager.Resource.Id.action_image = 2131165204;
		SocialManager.Resource.Id.action_menu_divider = 2131165205;
		SocialManager.Resource.Id.action_menu_presenter = 2131165206;
		SocialManager.Resource.Id.action_mode_bar = 2131165207;
		SocialManager.Resource.Id.action_mode_bar_stub = 2131165208;
		SocialManager.Resource.Id.action_mode_close_button = 2131165209;
		SocialManager.Resource.Id.action_text = 2131165210;
		SocialManager.Resource.Id.activity_chooser_view_content = 2131165212;
		SocialManager.Resource.Id.add = 2131165213;
		SocialManager.Resource.Id.adjust_height = 2131165214;
		SocialManager.Resource.Id.adjust_width = 2131165215;
		SocialManager.Resource.Id.alertTitle = 2131165216;
		SocialManager.Resource.Id.all = 2131165217;
		SocialManager.Resource.Id.ALT = 2131165184;
		SocialManager.Resource.Id.always = 2131165218;
		SocialManager.Resource.Id.async = 2131165219;
		SocialManager.Resource.Id.auto = 2131165220;
		SocialManager.Resource.Id.automatic = 2131165221;
		SocialManager.Resource.Id.beginning = 2131165222;
		SocialManager.Resource.Id.blocking = 2131165223;
		SocialManager.Resource.Id.bottom = 2131165224;
		SocialManager.Resource.Id.box_count = 2131165225;
		SocialManager.Resource.Id.browser_actions_header_text = 2131165226;
		SocialManager.Resource.Id.browser_actions_menu_items = 2131165229;
		SocialManager.Resource.Id.browser_actions_menu_item_icon = 2131165227;
		SocialManager.Resource.Id.browser_actions_menu_item_text = 2131165228;
		SocialManager.Resource.Id.browser_actions_menu_view = 2131165230;
		SocialManager.Resource.Id.button = 2131165231;
		SocialManager.Resource.Id.buttonPanel = 2131165232;
		SocialManager.Resource.Id.cancel_action = 2131165239;
		SocialManager.Resource.Id.cancel_button = 2131165240;
		SocialManager.Resource.Id.center = 2131165241;
		SocialManager.Resource.Id.center_horizontal = 2131165242;
		SocialManager.Resource.Id.center_vertical = 2131165243;
		SocialManager.Resource.Id.checkbox = 2131165244;
		SocialManager.Resource.Id.chronometer = 2131165245;
		SocialManager.Resource.Id.clip_horizontal = 2131165246;
		SocialManager.Resource.Id.clip_vertical = 2131165247;
		SocialManager.Resource.Id.collapseActionView = 2131165248;
		SocialManager.Resource.Id.com_facebook_body_frame = 2131165249;
		SocialManager.Resource.Id.com_facebook_button_xout = 2131165250;
		SocialManager.Resource.Id.com_facebook_device_auth_instructions = 2131165251;
		SocialManager.Resource.Id.com_facebook_fragment_container = 2131165252;
		SocialManager.Resource.Id.com_facebook_login_fragment_progress_bar = 2131165253;
		SocialManager.Resource.Id.com_facebook_smart_instructions_0 = 2131165254;
		SocialManager.Resource.Id.com_facebook_smart_instructions_or = 2131165255;
		SocialManager.Resource.Id.com_facebook_tooltip_bubble_view_bottom_pointer = 2131165256;
		SocialManager.Resource.Id.com_facebook_tooltip_bubble_view_text_body = 2131165257;
		SocialManager.Resource.Id.com_facebook_tooltip_bubble_view_top_pointer = 2131165258;
		SocialManager.Resource.Id.confirmation_code = 2131165259;
		SocialManager.Resource.Id.content = 2131165260;
		SocialManager.Resource.Id.contentPanel = 2131165261;
		SocialManager.Resource.Id.CTRL = 2131165185;
		SocialManager.Resource.Id.custom = 2131165262;
		SocialManager.Resource.Id.customPanel = 2131165263;
		SocialManager.Resource.Id.dark = 2131165264;
		SocialManager.Resource.Id.decor_content_parent = 2131165265;
		SocialManager.Resource.Id.default_activity_button = 2131165266;
		SocialManager.Resource.Id.disableHome = 2131165267;
		SocialManager.Resource.Id.display_always = 2131165268;
		SocialManager.Resource.Id.edit_query = 2131165269;
		SocialManager.Resource.Id.end = 2131165270;
		SocialManager.Resource.Id.end_padder = 2131165271;
		SocialManager.Resource.Id.expanded_menu = 2131165295;
		SocialManager.Resource.Id.expand_activities_button = 2131165294;
		SocialManager.Resource.Id.fill = 2131165296;
		SocialManager.Resource.Id.fill_horizontal = 2131165297;
		SocialManager.Resource.Id.fill_vertical = 2131165298;
		SocialManager.Resource.Id.forever = 2131165302;
		SocialManager.Resource.Id.FUNCTION = 2131165188;
		SocialManager.Resource.Id.group_divider = 2131165303;
		SocialManager.Resource.Id.home = 2131165304;
		SocialManager.Resource.Id.homeAsUp = 2131165305;
		SocialManager.Resource.Id.icon = 2131165306;
		SocialManager.Resource.Id.icon_group = 2131165307;
		SocialManager.Resource.Id.icon_only = 2131165308;
		SocialManager.Resource.Id.ifRoom = 2131165309;
		SocialManager.Resource.Id.image = 2131165310;
		SocialManager.Resource.Id.info = 2131165311;
		SocialManager.Resource.Id.inline = 2131165312;
		SocialManager.Resource.Id.italic = 2131165318;
		SocialManager.Resource.Id.large = 2131165327;
		SocialManager.Resource.Id.left = 2131165328;
		SocialManager.Resource.Id.light = 2131165329;
		SocialManager.Resource.Id.line1 = 2131165330;
		SocialManager.Resource.Id.line3 = 2131165331;
		SocialManager.Resource.Id.listMode = 2131165332;
		SocialManager.Resource.Id.list_item = 2131165335;
		SocialManager.Resource.Id.media_actions = 2131165336;
		SocialManager.Resource.Id.message = 2131165337;
		SocialManager.Resource.Id.messenger_send_button = 2131165338;
		SocialManager.Resource.Id.META = 2131165189;
		SocialManager.Resource.Id.middle = 2131165339;
		SocialManager.Resource.Id.multiply = 2131165340;
		SocialManager.Resource.Id.never = 2131165341;
		SocialManager.Resource.Id.never_display = 2131165342;
		SocialManager.Resource.Id.none = 2131165343;
		SocialManager.Resource.Id.normal = 2131165344;
		SocialManager.Resource.Id.notification_background = 2131165345;
		SocialManager.Resource.Id.notification_main_column = 2131165346;
		SocialManager.Resource.Id.notification_main_column_container = 2131165347;
		SocialManager.Resource.Id.open_graph = 2131165349;
		SocialManager.Resource.Id.page = 2131165350;
		SocialManager.Resource.Id.parentPanel = 2131165351;
		SocialManager.Resource.Id.progress_bar = 2131165352;
		SocialManager.Resource.Id.progress_circular = 2131165353;
		SocialManager.Resource.Id.progress_horizontal = 2131165354;
		SocialManager.Resource.Id.radio = 2131165355;
		SocialManager.Resource.Id.right = 2131165356;
		SocialManager.Resource.Id.right_icon = 2131165357;
		SocialManager.Resource.Id.right_side = 2131165358;
		SocialManager.Resource.Id.screen = 2131165359;
		SocialManager.Resource.Id.scrollIndicatorDown = 2131165360;
		SocialManager.Resource.Id.scrollIndicatorUp = 2131165361;
		SocialManager.Resource.Id.scrollView = 2131165362;
		SocialManager.Resource.Id.search_badge = 2131165363;
		SocialManager.Resource.Id.search_bar = 2131165364;
		SocialManager.Resource.Id.search_button = 2131165365;
		SocialManager.Resource.Id.search_close_btn = 2131165366;
		SocialManager.Resource.Id.search_edit_frame = 2131165367;
		SocialManager.Resource.Id.search_go_btn = 2131165368;
		SocialManager.Resource.Id.search_mag_icon = 2131165369;
		SocialManager.Resource.Id.search_plate = 2131165370;
		SocialManager.Resource.Id.search_src_text = 2131165371;
		SocialManager.Resource.Id.search_voice_btn = 2131165372;
		SocialManager.Resource.Id.select_dialog_listview = 2131165373;
		SocialManager.Resource.Id.SHIFT = 2131165191;
		SocialManager.Resource.Id.shortcut = 2131165374;
		SocialManager.Resource.Id.showCustom = 2131165375;
		SocialManager.Resource.Id.showHome = 2131165376;
		SocialManager.Resource.Id.showTitle = 2131165377;
		SocialManager.Resource.Id.small = 2131165378;
		SocialManager.Resource.Id.spacer = 2131165379;
		SocialManager.Resource.Id.split_action_bar = 2131165381;
		SocialManager.Resource.Id.src_atop = 2131165382;
		SocialManager.Resource.Id.src_in = 2131165383;
		SocialManager.Resource.Id.src_over = 2131165384;
		SocialManager.Resource.Id.standard = 2131165385;
		SocialManager.Resource.Id.start = 2131165386;
		SocialManager.Resource.Id.status_bar_latest_event_content = 2131165387;
		SocialManager.Resource.Id.submenuarrow = 2131165388;
		SocialManager.Resource.Id.submit_area = 2131165389;
		SocialManager.Resource.Id.SYM = 2131165192;
		SocialManager.Resource.Id.tabMode = 2131165391;
		SocialManager.Resource.Id.tag_transition_group = 2131165392;
		SocialManager.Resource.Id.tag_unhandled_key_event_manager = 2131165393;
		SocialManager.Resource.Id.tag_unhandled_key_listeners = 2131165394;
		SocialManager.Resource.Id.text = 2131165395;
		SocialManager.Resource.Id.text2 = 2131165396;
		SocialManager.Resource.Id.textSpacerNoButtons = 2131165397;
		SocialManager.Resource.Id.textSpacerNoTitle = 2131165398;
		SocialManager.Resource.Id.time = 2131165401;
		SocialManager.Resource.Id.title = 2131165402;
		SocialManager.Resource.Id.titleDividerNoCustom = 2131165403;
		SocialManager.Resource.Id.title_template = 2131165404;
		SocialManager.Resource.Id.top = 2131165405;
		SocialManager.Resource.Id.topPanel = 2131165406;
		SocialManager.Resource.Id.uniform = 2131165407;
		SocialManager.Resource.Id.unknown = 2131165408;
		SocialManager.Resource.Id.up = 2131165409;
		SocialManager.Resource.Id.useLogo = 2131165410;
		SocialManager.Resource.Id.wide = 2131165414;
		SocialManager.Resource.Id.withText = 2131165415;
		SocialManager.Resource.Id.wrap_content = 2131165416;
		SocialManager.Resource.Integer.abc_config_activityDefaultDur = 2131230720;
		SocialManager.Resource.Integer.abc_config_activityShortDur = 2131230721;
		SocialManager.Resource.Integer.cancel_button_image_alpha = 2131230722;
		SocialManager.Resource.Integer.config_tooltipAnimTime = 2131230723;
		SocialManager.Resource.Integer.google_play_services_version = 2131230724;
		SocialManager.Resource.Integer.status_bar_notification_info_maxnum = 2131230725;
		SocialManager.Resource.Layout.abc_action_bar_title_item = 2131296256;
		SocialManager.Resource.Layout.abc_action_bar_up_container = 2131296257;
		SocialManager.Resource.Layout.abc_action_menu_item_layout = 2131296258;
		SocialManager.Resource.Layout.abc_action_menu_layout = 2131296259;
		SocialManager.Resource.Layout.abc_action_mode_bar = 2131296260;
		SocialManager.Resource.Layout.abc_action_mode_close_item_material = 2131296261;
		SocialManager.Resource.Layout.abc_activity_chooser_view = 2131296262;
		SocialManager.Resource.Layout.abc_activity_chooser_view_list_item = 2131296263;
		SocialManager.Resource.Layout.abc_alert_dialog_button_bar_material = 2131296264;
		SocialManager.Resource.Layout.abc_alert_dialog_material = 2131296265;
		SocialManager.Resource.Layout.abc_alert_dialog_title_material = 2131296266;
		SocialManager.Resource.Layout.abc_cascading_menu_item_layout = 2131296267;
		SocialManager.Resource.Layout.abc_dialog_title_material = 2131296268;
		SocialManager.Resource.Layout.abc_expanded_menu_layout = 2131296269;
		SocialManager.Resource.Layout.abc_list_menu_item_checkbox = 2131296270;
		SocialManager.Resource.Layout.abc_list_menu_item_icon = 2131296271;
		SocialManager.Resource.Layout.abc_list_menu_item_layout = 2131296272;
		SocialManager.Resource.Layout.abc_list_menu_item_radio = 2131296273;
		SocialManager.Resource.Layout.abc_popup_menu_header_item_layout = 2131296274;
		SocialManager.Resource.Layout.abc_popup_menu_item_layout = 2131296275;
		SocialManager.Resource.Layout.abc_screen_content_include = 2131296276;
		SocialManager.Resource.Layout.abc_screen_simple = 2131296277;
		SocialManager.Resource.Layout.abc_screen_simple_overlay_action_mode = 2131296278;
		SocialManager.Resource.Layout.abc_screen_toolbar = 2131296279;
		SocialManager.Resource.Layout.abc_search_dropdown_item_icons_2line = 2131296280;
		SocialManager.Resource.Layout.abc_search_view = 2131296281;
		SocialManager.Resource.Layout.abc_select_dialog_material = 2131296282;
		SocialManager.Resource.Layout.abc_tooltip = 2131296283;
		SocialManager.Resource.Layout.browser_actions_context_menu_page = 2131296284;
		SocialManager.Resource.Layout.browser_actions_context_menu_row = 2131296285;
		SocialManager.Resource.Layout.com_facebook_activity_layout = 2131296286;
		SocialManager.Resource.Layout.com_facebook_device_auth_dialog_fragment = 2131296287;
		SocialManager.Resource.Layout.com_facebook_login_fragment = 2131296288;
		SocialManager.Resource.Layout.com_facebook_smart_device_dialog_fragment = 2131296289;
		SocialManager.Resource.Layout.com_facebook_tooltip_bubble = 2131296290;
		SocialManager.Resource.Layout.messenger_button_send_blue_large = 2131296303;
		SocialManager.Resource.Layout.messenger_button_send_blue_round = 2131296304;
		SocialManager.Resource.Layout.messenger_button_send_blue_small = 2131296305;
		SocialManager.Resource.Layout.messenger_button_send_white_large = 2131296306;
		SocialManager.Resource.Layout.messenger_button_send_white_round = 2131296307;
		SocialManager.Resource.Layout.messenger_button_send_white_small = 2131296308;
		SocialManager.Resource.Layout.notification_action = 2131296309;
		SocialManager.Resource.Layout.notification_action_tombstone = 2131296310;
		SocialManager.Resource.Layout.notification_media_action = 2131296311;
		SocialManager.Resource.Layout.notification_media_cancel_action = 2131296312;
		SocialManager.Resource.Layout.notification_template_big_media = 2131296313;
		SocialManager.Resource.Layout.notification_template_big_media_custom = 2131296314;
		SocialManager.Resource.Layout.notification_template_big_media_narrow = 2131296315;
		SocialManager.Resource.Layout.notification_template_big_media_narrow_custom = 2131296316;
		SocialManager.Resource.Layout.notification_template_custom_big = 2131296317;
		SocialManager.Resource.Layout.notification_template_icon_group = 2131296318;
		SocialManager.Resource.Layout.notification_template_lines_media = 2131296319;
		SocialManager.Resource.Layout.notification_template_media = 2131296320;
		SocialManager.Resource.Layout.notification_template_media_custom = 2131296321;
		SocialManager.Resource.Layout.notification_template_part_chronometer = 2131296322;
		SocialManager.Resource.Layout.notification_template_part_time = 2131296323;
		SocialManager.Resource.Layout.select_dialog_item_material = 2131296325;
		SocialManager.Resource.Layout.select_dialog_multichoice_material = 2131296326;
		SocialManager.Resource.Layout.select_dialog_singlechoice_material = 2131296327;
		SocialManager.Resource.Layout.support_simple_spinner_dropdown_item = 2131296328;
		SocialManager.Resource.String.abc_action_bar_home_description = 2131427330;
		SocialManager.Resource.String.abc_action_bar_up_description = 2131427331;
		SocialManager.Resource.String.abc_action_menu_overflow_description = 2131427332;
		SocialManager.Resource.String.abc_action_mode_done = 2131427333;
		SocialManager.Resource.String.abc_activitychooserview_choose_application = 2131427335;
		SocialManager.Resource.String.abc_activity_chooser_view_see_all = 2131427334;
		SocialManager.Resource.String.abc_capital_off = 2131427336;
		SocialManager.Resource.String.abc_capital_on = 2131427337;
		SocialManager.Resource.String.abc_font_family_body_1_material = 2131427338;
		SocialManager.Resource.String.abc_font_family_body_2_material = 2131427339;
		SocialManager.Resource.String.abc_font_family_button_material = 2131427340;
		SocialManager.Resource.String.abc_font_family_caption_material = 2131427341;
		SocialManager.Resource.String.abc_font_family_display_1_material = 2131427342;
		SocialManager.Resource.String.abc_font_family_display_2_material = 2131427343;
		SocialManager.Resource.String.abc_font_family_display_3_material = 2131427344;
		SocialManager.Resource.String.abc_font_family_display_4_material = 2131427345;
		SocialManager.Resource.String.abc_font_family_headline_material = 2131427346;
		SocialManager.Resource.String.abc_font_family_menu_material = 2131427347;
		SocialManager.Resource.String.abc_font_family_subhead_material = 2131427348;
		SocialManager.Resource.String.abc_font_family_title_material = 2131427349;
		SocialManager.Resource.String.abc_menu_alt_shortcut_label = 2131427350;
		SocialManager.Resource.String.abc_menu_ctrl_shortcut_label = 2131427351;
		SocialManager.Resource.String.abc_menu_delete_shortcut_label = 2131427352;
		SocialManager.Resource.String.abc_menu_enter_shortcut_label = 2131427353;
		SocialManager.Resource.String.abc_menu_function_shortcut_label = 2131427354;
		SocialManager.Resource.String.abc_menu_meta_shortcut_label = 2131427355;
		SocialManager.Resource.String.abc_menu_shift_shortcut_label = 2131427356;
		SocialManager.Resource.String.abc_menu_space_shortcut_label = 2131427357;
		SocialManager.Resource.String.abc_menu_sym_shortcut_label = 2131427358;
		SocialManager.Resource.String.abc_prepend_shortcut_label = 2131427359;
		SocialManager.Resource.String.abc_searchview_description_clear = 2131427361;
		SocialManager.Resource.String.abc_searchview_description_query = 2131427362;
		SocialManager.Resource.String.abc_searchview_description_search = 2131427363;
		SocialManager.Resource.String.abc_searchview_description_submit = 2131427364;
		SocialManager.Resource.String.abc_searchview_description_voice = 2131427365;
		SocialManager.Resource.String.abc_search_hint = 2131427360;
		SocialManager.Resource.String.abc_shareactionprovider_share_with = 2131427366;
		SocialManager.Resource.String.abc_shareactionprovider_share_with_application = 2131427367;
		SocialManager.Resource.String.abc_toolbar_collapse_description = 2131427368;
		SocialManager.Resource.String.ApplicationName = 2131427328;
		SocialManager.Resource.String.common_google_play_services_enable_button = 2131427393;
		SocialManager.Resource.String.common_google_play_services_enable_text = 2131427394;
		SocialManager.Resource.String.common_google_play_services_enable_title = 2131427395;
		SocialManager.Resource.String.common_google_play_services_install_button = 2131427396;
		SocialManager.Resource.String.common_google_play_services_install_text = 2131427397;
		SocialManager.Resource.String.common_google_play_services_install_title = 2131427398;
		SocialManager.Resource.String.common_google_play_services_notification_channel_name = 2131427399;
		SocialManager.Resource.String.common_google_play_services_notification_ticker = 2131427400;
		SocialManager.Resource.String.common_google_play_services_unknown_issue = 2131427401;
		SocialManager.Resource.String.common_google_play_services_unsupported_text = 2131427402;
		SocialManager.Resource.String.common_google_play_services_update_button = 2131427403;
		SocialManager.Resource.String.common_google_play_services_update_text = 2131427404;
		SocialManager.Resource.String.common_google_play_services_update_title = 2131427405;
		SocialManager.Resource.String.common_google_play_services_updating_text = 2131427406;
		SocialManager.Resource.String.common_google_play_services_wear_update_text = 2131427407;
		SocialManager.Resource.String.common_open_on_phone = 2131427408;
		SocialManager.Resource.String.common_signin_button_text = 2131427409;
		SocialManager.Resource.String.common_signin_button_text_long = 2131427410;
		SocialManager.Resource.String.com_facebook_device_auth_instructions = 2131427370;
		SocialManager.Resource.String.com_facebook_image_download_unknown_error = 2131427371;
		SocialManager.Resource.String.com_facebook_internet_permission_error_message = 2131427372;
		SocialManager.Resource.String.com_facebook_internet_permission_error_title = 2131427373;
		SocialManager.Resource.String.com_facebook_like_button_liked = 2131427374;
		SocialManager.Resource.String.com_facebook_like_button_not_liked = 2131427375;
		SocialManager.Resource.String.com_facebook_loading = 2131427376;
		SocialManager.Resource.String.com_facebook_loginview_cancel_action = 2131427377;
		SocialManager.Resource.String.com_facebook_loginview_logged_in_as = 2131427383;
		SocialManager.Resource.String.com_facebook_loginview_logged_in_using_facebook = 2131427384;
		SocialManager.Resource.String.com_facebook_loginview_log_in_button = 2131427378;
		SocialManager.Resource.String.com_facebook_loginview_log_in_button_continue = 2131427379;
		SocialManager.Resource.String.com_facebook_loginview_log_in_button_long = 2131427380;
		SocialManager.Resource.String.com_facebook_loginview_log_out_action = 2131427381;
		SocialManager.Resource.String.com_facebook_loginview_log_out_button = 2131427382;
		SocialManager.Resource.String.com_facebook_send_button_text = 2131427385;
		SocialManager.Resource.String.com_facebook_share_button_text = 2131427386;
		SocialManager.Resource.String.com_facebook_smart_device_instructions = 2131427387;
		SocialManager.Resource.String.com_facebook_smart_device_instructions_or = 2131427388;
		SocialManager.Resource.String.com_facebook_smart_login_confirmation_cancel = 2131427389;
		SocialManager.Resource.String.com_facebook_smart_login_confirmation_continue_as = 2131427390;
		SocialManager.Resource.String.com_facebook_smart_login_confirmation_title = 2131427391;
		SocialManager.Resource.String.com_facebook_tooltip_default = 2131427392;
		SocialManager.Resource.String.Hello = 2131427329;
		SocialManager.Resource.String.library_name = 2131427536;
		SocialManager.Resource.String.messenger_send_button_text = 2131427537;
		SocialManager.Resource.String.search_menu_title = 2131427546;
		SocialManager.Resource.String.status_bar_notification_info_overflow = 2131427547;
		SocialManager.Resource.Style.AlertDialog_AppCompat = 2131492864;
		SocialManager.Resource.Style.AlertDialog_AppCompat_Light = 2131492865;
		SocialManager.Resource.Style.Animation_AppCompat_Dialog = 2131492866;
		SocialManager.Resource.Style.Animation_AppCompat_DropDownUp = 2131492867;
		SocialManager.Resource.Style.Animation_AppCompat_Tooltip = 2131492868;
		SocialManager.Resource.Style.Base_AlertDialog_AppCompat = 2131492869;
		SocialManager.Resource.Style.Base_AlertDialog_AppCompat_Light = 2131492870;
		SocialManager.Resource.Style.Base_Animation_AppCompat_Dialog = 2131492871;
		SocialManager.Resource.Style.Base_Animation_AppCompat_DropDownUp = 2131492872;
		SocialManager.Resource.Style.Base_Animation_AppCompat_Tooltip = 2131492873;
		SocialManager.Resource.Style.Base_CardView = 2131492874;
		SocialManager.Resource.Style.Base_DialogWindowTitleBackground_AppCompat = 2131492876;
		SocialManager.Resource.Style.Base_DialogWindowTitle_AppCompat = 2131492875;
		SocialManager.Resource.Style.Base_TextAppearance_AppCompat = 2131492877;
		SocialManager.Resource.Style.Base_TextAppearance_AppCompat_Body1 = 2131492878;
		SocialManager.Resource.Style.Base_TextAppearance_AppCompat_Body2 = 2131492879;
		SocialManager.Resource.Style.Base_TextAppearance_AppCompat_Button = 2131492880;
		SocialManager.Resource.Style.Base_TextAppearance_AppCompat_Caption = 2131492881;
		SocialManager.Resource.Style.Base_TextAppearance_AppCompat_Display1 = 2131492882;
		SocialManager.Resource.Style.Base_TextAppearance_AppCompat_Display2 = 2131492883;
		SocialManager.Resource.Style.Base_TextAppearance_AppCompat_Display3 = 2131492884;
		SocialManager.Resource.Style.Base_TextAppearance_AppCompat_Display4 = 2131492885;
		SocialManager.Resource.Style.Base_TextAppearance_AppCompat_Headline = 2131492886;
		SocialManager.Resource.Style.Base_TextAppearance_AppCompat_Inverse = 2131492887;
		SocialManager.Resource.Style.Base_TextAppearance_AppCompat_Large = 2131492888;
		SocialManager.Resource.Style.Base_TextAppearance_AppCompat_Large_Inverse = 2131492889;
		SocialManager.Resource.Style.Base_TextAppearance_AppCompat_Light_Widget_PopupMenu_Large = 2131492890;
		SocialManager.Resource.Style.Base_TextAppearance_AppCompat_Light_Widget_PopupMenu_Small = 2131492891;
		SocialManager.Resource.Style.Base_TextAppearance_AppCompat_Medium = 2131492892;
		SocialManager.Resource.Style.Base_TextAppearance_AppCompat_Medium_Inverse = 2131492893;
		SocialManager.Resource.Style.Base_TextAppearance_AppCompat_Menu = 2131492894;
		SocialManager.Resource.Style.Base_TextAppearance_AppCompat_SearchResult = 2131492895;
		SocialManager.Resource.Style.Base_TextAppearance_AppCompat_SearchResult_Subtitle = 2131492896;
		SocialManager.Resource.Style.Base_TextAppearance_AppCompat_SearchResult_Title = 2131492897;
		SocialManager.Resource.Style.Base_TextAppearance_AppCompat_Small = 2131492898;
		SocialManager.Resource.Style.Base_TextAppearance_AppCompat_Small_Inverse = 2131492899;
		SocialManager.Resource.Style.Base_TextAppearance_AppCompat_Subhead = 2131492900;
		SocialManager.Resource.Style.Base_TextAppearance_AppCompat_Subhead_Inverse = 2131492901;
		SocialManager.Resource.Style.Base_TextAppearance_AppCompat_Title = 2131492902;
		SocialManager.Resource.Style.Base_TextAppearance_AppCompat_Title_Inverse = 2131492903;
		SocialManager.Resource.Style.Base_TextAppearance_AppCompat_Tooltip = 2131492904;
		SocialManager.Resource.Style.Base_TextAppearance_AppCompat_Widget_ActionBar_Menu = 2131492905;
		SocialManager.Resource.Style.Base_TextAppearance_AppCompat_Widget_ActionBar_Subtitle = 2131492906;
		SocialManager.Resource.Style.Base_TextAppearance_AppCompat_Widget_ActionBar_Subtitle_Inverse = 2131492907;
		SocialManager.Resource.Style.Base_TextAppearance_AppCompat_Widget_ActionBar_Title = 2131492908;
		SocialManager.Resource.Style.Base_TextAppearance_AppCompat_Widget_ActionBar_Title_Inverse = 2131492909;
		SocialManager.Resource.Style.Base_TextAppearance_AppCompat_Widget_ActionMode_Subtitle = 2131492910;
		SocialManager.Resource.Style.Base_TextAppearance_AppCompat_Widget_ActionMode_Title = 2131492911;
		SocialManager.Resource.Style.Base_TextAppearance_AppCompat_Widget_Button = 2131492912;
		SocialManager.Resource.Style.Base_TextAppearance_AppCompat_Widget_Button_Borderless_Colored = 2131492913;
		SocialManager.Resource.Style.Base_TextAppearance_AppCompat_Widget_Button_Colored = 2131492914;
		SocialManager.Resource.Style.Base_TextAppearance_AppCompat_Widget_Button_Inverse = 2131492915;
		SocialManager.Resource.Style.Base_TextAppearance_AppCompat_Widget_DropDownItem = 2131492916;
		SocialManager.Resource.Style.Base_TextAppearance_AppCompat_Widget_PopupMenu_Header = 2131492917;
		SocialManager.Resource.Style.Base_TextAppearance_AppCompat_Widget_PopupMenu_Large = 2131492918;
		SocialManager.Resource.Style.Base_TextAppearance_AppCompat_Widget_PopupMenu_Small = 2131492919;
		SocialManager.Resource.Style.Base_TextAppearance_AppCompat_Widget_Switch = 2131492920;
		SocialManager.Resource.Style.Base_TextAppearance_AppCompat_Widget_TextView_SpinnerItem = 2131492921;
		SocialManager.Resource.Style.Base_TextAppearance_Widget_AppCompat_ExpandedMenu_Item = 2131492922;
		SocialManager.Resource.Style.Base_TextAppearance_Widget_AppCompat_Toolbar_Subtitle = 2131492923;
		SocialManager.Resource.Style.Base_TextAppearance_Widget_AppCompat_Toolbar_Title = 2131492924;
		SocialManager.Resource.Style.Base_ThemeOverlay_AppCompat = 2131492939;
		SocialManager.Resource.Style.Base_ThemeOverlay_AppCompat_ActionBar = 2131492940;
		SocialManager.Resource.Style.Base_ThemeOverlay_AppCompat_Dark = 2131492941;
		SocialManager.Resource.Style.Base_ThemeOverlay_AppCompat_Dark_ActionBar = 2131492942;
		SocialManager.Resource.Style.Base_ThemeOverlay_AppCompat_Dialog = 2131492943;
		SocialManager.Resource.Style.Base_ThemeOverlay_AppCompat_Dialog_Alert = 2131492944;
		SocialManager.Resource.Style.Base_ThemeOverlay_AppCompat_Light = 2131492945;
		SocialManager.Resource.Style.Base_Theme_AppCompat = 2131492925;
		SocialManager.Resource.Style.Base_Theme_AppCompat_CompactMenu = 2131492926;
		SocialManager.Resource.Style.Base_Theme_AppCompat_Dialog = 2131492927;
		SocialManager.Resource.Style.Base_Theme_AppCompat_DialogWhenLarge = 2131492931;
		SocialManager.Resource.Style.Base_Theme_AppCompat_Dialog_Alert = 2131492928;
		SocialManager.Resource.Style.Base_Theme_AppCompat_Dialog_FixedSize = 2131492929;
		SocialManager.Resource.Style.Base_Theme_AppCompat_Dialog_MinWidth = 2131492930;
		SocialManager.Resource.Style.Base_Theme_AppCompat_Light = 2131492932;
		SocialManager.Resource.Style.Base_Theme_AppCompat_Light_DarkActionBar = 2131492933;
		SocialManager.Resource.Style.Base_Theme_AppCompat_Light_Dialog = 2131492934;
		SocialManager.Resource.Style.Base_Theme_AppCompat_Light_DialogWhenLarge = 2131492938;
		SocialManager.Resource.Style.Base_Theme_AppCompat_Light_Dialog_Alert = 2131492935;
		SocialManager.Resource.Style.Base_Theme_AppCompat_Light_Dialog_FixedSize = 2131492936;
		SocialManager.Resource.Style.Base_Theme_AppCompat_Light_Dialog_MinWidth = 2131492937;
		SocialManager.Resource.Style.Base_V21_ThemeOverlay_AppCompat_Dialog = 2131492950;
		SocialManager.Resource.Style.Base_V21_Theme_AppCompat = 2131492946;
		SocialManager.Resource.Style.Base_V21_Theme_AppCompat_Dialog = 2131492947;
		SocialManager.Resource.Style.Base_V21_Theme_AppCompat_Light = 2131492948;
		SocialManager.Resource.Style.Base_V21_Theme_AppCompat_Light_Dialog = 2131492949;
		SocialManager.Resource.Style.Base_V22_Theme_AppCompat = 2131492951;
		SocialManager.Resource.Style.Base_V22_Theme_AppCompat_Light = 2131492952;
		SocialManager.Resource.Style.Base_V23_Theme_AppCompat = 2131492953;
		SocialManager.Resource.Style.Base_V23_Theme_AppCompat_Light = 2131492954;
		SocialManager.Resource.Style.Base_V26_Theme_AppCompat = 2131492955;
		SocialManager.Resource.Style.Base_V26_Theme_AppCompat_Light = 2131492956;
		SocialManager.Resource.Style.Base_V26_Widget_AppCompat_Toolbar = 2131492957;
		SocialManager.Resource.Style.Base_V28_Theme_AppCompat = 2131492958;
		SocialManager.Resource.Style.Base_V28_Theme_AppCompat_Light = 2131492959;
		SocialManager.Resource.Style.Base_V7_ThemeOverlay_AppCompat_Dialog = 2131492964;
		SocialManager.Resource.Style.Base_V7_Theme_AppCompat = 2131492960;
		SocialManager.Resource.Style.Base_V7_Theme_AppCompat_Dialog = 2131492961;
		SocialManager.Resource.Style.Base_V7_Theme_AppCompat_Light = 2131492962;
		SocialManager.Resource.Style.Base_V7_Theme_AppCompat_Light_Dialog = 2131492963;
		SocialManager.Resource.Style.Base_V7_Widget_AppCompat_AutoCompleteTextView = 2131492965;
		SocialManager.Resource.Style.Base_V7_Widget_AppCompat_EditText = 2131492966;
		SocialManager.Resource.Style.Base_V7_Widget_AppCompat_Toolbar = 2131492967;
		SocialManager.Resource.Style.Base_Widget_AppCompat_ActionBar = 2131492968;
		SocialManager.Resource.Style.Base_Widget_AppCompat_ActionBar_Solid = 2131492969;
		SocialManager.Resource.Style.Base_Widget_AppCompat_ActionBar_TabBar = 2131492970;
		SocialManager.Resource.Style.Base_Widget_AppCompat_ActionBar_TabText = 2131492971;
		SocialManager.Resource.Style.Base_Widget_AppCompat_ActionBar_TabView = 2131492972;
		SocialManager.Resource.Style.Base_Widget_AppCompat_ActionButton = 2131492973;
		SocialManager.Resource.Style.Base_Widget_AppCompat_ActionButton_CloseMode = 2131492974;
		SocialManager.Resource.Style.Base_Widget_AppCompat_ActionButton_Overflow = 2131492975;
		SocialManager.Resource.Style.Base_Widget_AppCompat_ActionMode = 2131492976;
		SocialManager.Resource.Style.Base_Widget_AppCompat_ActivityChooserView = 2131492977;
		SocialManager.Resource.Style.Base_Widget_AppCompat_AutoCompleteTextView = 2131492978;
		SocialManager.Resource.Style.Base_Widget_AppCompat_Button = 2131492979;
		SocialManager.Resource.Style.Base_Widget_AppCompat_ButtonBar = 2131492985;
		SocialManager.Resource.Style.Base_Widget_AppCompat_ButtonBar_AlertDialog = 2131492986;
		SocialManager.Resource.Style.Base_Widget_AppCompat_Button_Borderless = 2131492980;
		SocialManager.Resource.Style.Base_Widget_AppCompat_Button_Borderless_Colored = 2131492981;
		SocialManager.Resource.Style.Base_Widget_AppCompat_Button_ButtonBar_AlertDialog = 2131492982;
		SocialManager.Resource.Style.Base_Widget_AppCompat_Button_Colored = 2131492983;
		SocialManager.Resource.Style.Base_Widget_AppCompat_Button_Small = 2131492984;
		SocialManager.Resource.Style.Base_Widget_AppCompat_CompoundButton_CheckBox = 2131492987;
		SocialManager.Resource.Style.Base_Widget_AppCompat_CompoundButton_RadioButton = 2131492988;
		SocialManager.Resource.Style.Base_Widget_AppCompat_CompoundButton_Switch = 2131492989;
		SocialManager.Resource.Style.Base_Widget_AppCompat_DrawerArrowToggle = 2131492990;
		SocialManager.Resource.Style.Base_Widget_AppCompat_DrawerArrowToggle_Common = 2131492991;
		SocialManager.Resource.Style.Base_Widget_AppCompat_DropDownItem_Spinner = 2131492992;
		SocialManager.Resource.Style.Base_Widget_AppCompat_EditText = 2131492993;
		SocialManager.Resource.Style.Base_Widget_AppCompat_ImageButton = 2131492994;
		SocialManager.Resource.Style.Base_Widget_AppCompat_Light_ActionBar = 2131492995;
		SocialManager.Resource.Style.Base_Widget_AppCompat_Light_ActionBar_Solid = 2131492996;
		SocialManager.Resource.Style.Base_Widget_AppCompat_Light_ActionBar_TabBar = 2131492997;
		SocialManager.Resource.Style.Base_Widget_AppCompat_Light_ActionBar_TabText = 2131492998;
		SocialManager.Resource.Style.Base_Widget_AppCompat_Light_ActionBar_TabText_Inverse = 2131492999;
		SocialManager.Resource.Style.Base_Widget_AppCompat_Light_ActionBar_TabView = 2131493000;
		SocialManager.Resource.Style.Base_Widget_AppCompat_Light_PopupMenu = 2131493001;
		SocialManager.Resource.Style.Base_Widget_AppCompat_Light_PopupMenu_Overflow = 2131493002;
		SocialManager.Resource.Style.Base_Widget_AppCompat_ListMenuView = 2131493003;
		SocialManager.Resource.Style.Base_Widget_AppCompat_ListPopupWindow = 2131493004;
		SocialManager.Resource.Style.Base_Widget_AppCompat_ListView = 2131493005;
		SocialManager.Resource.Style.Base_Widget_AppCompat_ListView_DropDown = 2131493006;
		SocialManager.Resource.Style.Base_Widget_AppCompat_ListView_Menu = 2131493007;
		SocialManager.Resource.Style.Base_Widget_AppCompat_PopupMenu = 2131493008;
		SocialManager.Resource.Style.Base_Widget_AppCompat_PopupMenu_Overflow = 2131493009;
		SocialManager.Resource.Style.Base_Widget_AppCompat_PopupWindow = 2131493010;
		SocialManager.Resource.Style.Base_Widget_AppCompat_ProgressBar = 2131493011;
		SocialManager.Resource.Style.Base_Widget_AppCompat_ProgressBar_Horizontal = 2131493012;
		SocialManager.Resource.Style.Base_Widget_AppCompat_RatingBar = 2131493013;
		SocialManager.Resource.Style.Base_Widget_AppCompat_RatingBar_Indicator = 2131493014;
		SocialManager.Resource.Style.Base_Widget_AppCompat_RatingBar_Small = 2131493015;
		SocialManager.Resource.Style.Base_Widget_AppCompat_SearchView = 2131493016;
		SocialManager.Resource.Style.Base_Widget_AppCompat_SearchView_ActionBar = 2131493017;
		SocialManager.Resource.Style.Base_Widget_AppCompat_SeekBar = 2131493018;
		SocialManager.Resource.Style.Base_Widget_AppCompat_SeekBar_Discrete = 2131493019;
		SocialManager.Resource.Style.Base_Widget_AppCompat_Spinner = 2131493020;
		SocialManager.Resource.Style.Base_Widget_AppCompat_Spinner_Underlined = 2131493021;
		SocialManager.Resource.Style.Base_Widget_AppCompat_TextView_SpinnerItem = 2131493022;
		SocialManager.Resource.Style.Base_Widget_AppCompat_Toolbar = 2131493023;
		SocialManager.Resource.Style.Base_Widget_AppCompat_Toolbar_Button_Navigation = 2131493024;
		SocialManager.Resource.Style.CardView = 2131493025;
		SocialManager.Resource.Style.CardView_Dark = 2131493026;
		SocialManager.Resource.Style.CardView_Light = 2131493027;
		SocialManager.Resource.Style.com_facebook_activity_theme = 2131493245;
		SocialManager.Resource.Style.com_facebook_auth_dialog = 2131493246;
		SocialManager.Resource.Style.com_facebook_auth_dialog_instructions_textview = 2131493247;
		SocialManager.Resource.Style.com_facebook_button = 2131493248;
		SocialManager.Resource.Style.com_facebook_button_like = 2131493249;
		SocialManager.Resource.Style.com_facebook_button_send = 2131493250;
		SocialManager.Resource.Style.com_facebook_button_share = 2131493251;
		SocialManager.Resource.Style.com_facebook_loginview_default_style = 2131493252;
		SocialManager.Resource.Style.MessengerButton = 2131493039;
		SocialManager.Resource.Style.MessengerButtonText = 2131493046;
		SocialManager.Resource.Style.MessengerButtonText_Blue = 2131493047;
		SocialManager.Resource.Style.MessengerButtonText_Blue_Large = 2131493048;
		SocialManager.Resource.Style.MessengerButtonText_Blue_Small = 2131493049;
		SocialManager.Resource.Style.MessengerButtonText_White = 2131493050;
		SocialManager.Resource.Style.MessengerButtonText_White_Large = 2131493051;
		SocialManager.Resource.Style.MessengerButtonText_White_Small = 2131493052;
		SocialManager.Resource.Style.MessengerButton_Blue = 2131493040;
		SocialManager.Resource.Style.MessengerButton_Blue_Large = 2131493041;
		SocialManager.Resource.Style.MessengerButton_Blue_Small = 2131493042;
		SocialManager.Resource.Style.MessengerButton_White = 2131493043;
		SocialManager.Resource.Style.MessengerButton_White_Large = 2131493044;
		SocialManager.Resource.Style.MessengerButton_White_Small = 2131493045;
		SocialManager.Resource.Style.Platform_AppCompat = 2131493053;
		SocialManager.Resource.Style.Platform_AppCompat_Light = 2131493054;
		SocialManager.Resource.Style.Platform_ThemeOverlay_AppCompat = 2131493055;
		SocialManager.Resource.Style.Platform_ThemeOverlay_AppCompat_Dark = 2131493056;
		SocialManager.Resource.Style.Platform_ThemeOverlay_AppCompat_Light = 2131493057;
		SocialManager.Resource.Style.Platform_V21_AppCompat = 2131493058;
		SocialManager.Resource.Style.Platform_V21_AppCompat_Light = 2131493059;
		SocialManager.Resource.Style.Platform_V25_AppCompat = 2131493060;
		SocialManager.Resource.Style.Platform_V25_AppCompat_Light = 2131493061;
		SocialManager.Resource.Style.Platform_Widget_AppCompat_Spinner = 2131493062;
		SocialManager.Resource.Style.RtlOverlay_DialogWindowTitle_AppCompat = 2131493063;
		SocialManager.Resource.Style.RtlOverlay_Widget_AppCompat_ActionBar_TitleItem = 2131493064;
		SocialManager.Resource.Style.RtlOverlay_Widget_AppCompat_DialogTitle_Icon = 2131493065;
		SocialManager.Resource.Style.RtlOverlay_Widget_AppCompat_PopupMenuItem = 2131493066;
		SocialManager.Resource.Style.RtlOverlay_Widget_AppCompat_PopupMenuItem_InternalGroup = 2131493067;
		SocialManager.Resource.Style.RtlOverlay_Widget_AppCompat_PopupMenuItem_Shortcut = 2131493068;
		SocialManager.Resource.Style.RtlOverlay_Widget_AppCompat_PopupMenuItem_SubmenuArrow = 2131493069;
		SocialManager.Resource.Style.RtlOverlay_Widget_AppCompat_PopupMenuItem_Text = 2131493070;
		SocialManager.Resource.Style.RtlOverlay_Widget_AppCompat_PopupMenuItem_Title = 2131493071;
		SocialManager.Resource.Style.RtlOverlay_Widget_AppCompat_SearchView_MagIcon = 2131493077;
		SocialManager.Resource.Style.RtlOverlay_Widget_AppCompat_Search_DropDown = 2131493072;
		SocialManager.Resource.Style.RtlOverlay_Widget_AppCompat_Search_DropDown_Icon1 = 2131493073;
		SocialManager.Resource.Style.RtlOverlay_Widget_AppCompat_Search_DropDown_Icon2 = 2131493074;
		SocialManager.Resource.Style.RtlOverlay_Widget_AppCompat_Search_DropDown_Query = 2131493075;
		SocialManager.Resource.Style.RtlOverlay_Widget_AppCompat_Search_DropDown_Text = 2131493076;
		SocialManager.Resource.Style.RtlUnderlay_Widget_AppCompat_ActionButton = 2131493078;
		SocialManager.Resource.Style.RtlUnderlay_Widget_AppCompat_ActionButton_Overflow = 2131493079;
		SocialManager.Resource.Style.TextAppearance_AppCompat = 2131493080;
		SocialManager.Resource.Style.TextAppearance_AppCompat_Body1 = 2131493081;
		SocialManager.Resource.Style.TextAppearance_AppCompat_Body2 = 2131493082;
		SocialManager.Resource.Style.TextAppearance_AppCompat_Button = 2131493083;
		SocialManager.Resource.Style.TextAppearance_AppCompat_Caption = 2131493084;
		SocialManager.Resource.Style.TextAppearance_AppCompat_Display1 = 2131493085;
		SocialManager.Resource.Style.TextAppearance_AppCompat_Display2 = 2131493086;
		SocialManager.Resource.Style.TextAppearance_AppCompat_Display3 = 2131493087;
		SocialManager.Resource.Style.TextAppearance_AppCompat_Display4 = 2131493088;
		SocialManager.Resource.Style.TextAppearance_AppCompat_Headline = 2131493089;
		SocialManager.Resource.Style.TextAppearance_AppCompat_Inverse = 2131493090;
		SocialManager.Resource.Style.TextAppearance_AppCompat_Large = 2131493091;
		SocialManager.Resource.Style.TextAppearance_AppCompat_Large_Inverse = 2131493092;
		SocialManager.Resource.Style.TextAppearance_AppCompat_Light_SearchResult_Subtitle = 2131493093;
		SocialManager.Resource.Style.TextAppearance_AppCompat_Light_SearchResult_Title = 2131493094;
		SocialManager.Resource.Style.TextAppearance_AppCompat_Light_Widget_PopupMenu_Large = 2131493095;
		SocialManager.Resource.Style.TextAppearance_AppCompat_Light_Widget_PopupMenu_Small = 2131493096;
		SocialManager.Resource.Style.TextAppearance_AppCompat_Medium = 2131493097;
		SocialManager.Resource.Style.TextAppearance_AppCompat_Medium_Inverse = 2131493098;
		SocialManager.Resource.Style.TextAppearance_AppCompat_Menu = 2131493099;
		SocialManager.Resource.Style.TextAppearance_AppCompat_SearchResult_Subtitle = 2131493100;
		SocialManager.Resource.Style.TextAppearance_AppCompat_SearchResult_Title = 2131493101;
		SocialManager.Resource.Style.TextAppearance_AppCompat_Small = 2131493102;
		SocialManager.Resource.Style.TextAppearance_AppCompat_Small_Inverse = 2131493103;
		SocialManager.Resource.Style.TextAppearance_AppCompat_Subhead = 2131493104;
		SocialManager.Resource.Style.TextAppearance_AppCompat_Subhead_Inverse = 2131493105;
		SocialManager.Resource.Style.TextAppearance_AppCompat_Title = 2131493106;
		SocialManager.Resource.Style.TextAppearance_AppCompat_Title_Inverse = 2131493107;
		SocialManager.Resource.Style.TextAppearance_AppCompat_Tooltip = 2131493108;
		SocialManager.Resource.Style.TextAppearance_AppCompat_Widget_ActionBar_Menu = 2131493109;
		SocialManager.Resource.Style.TextAppearance_AppCompat_Widget_ActionBar_Subtitle = 2131493110;
		SocialManager.Resource.Style.TextAppearance_AppCompat_Widget_ActionBar_Subtitle_Inverse = 2131493111;
		SocialManager.Resource.Style.TextAppearance_AppCompat_Widget_ActionBar_Title = 2131493112;
		SocialManager.Resource.Style.TextAppearance_AppCompat_Widget_ActionBar_Title_Inverse = 2131493113;
		SocialManager.Resource.Style.TextAppearance_AppCompat_Widget_ActionMode_Subtitle = 2131493114;
		SocialManager.Resource.Style.TextAppearance_AppCompat_Widget_ActionMode_Subtitle_Inverse = 2131493115;
		SocialManager.Resource.Style.TextAppearance_AppCompat_Widget_ActionMode_Title = 2131493116;
		SocialManager.Resource.Style.TextAppearance_AppCompat_Widget_ActionMode_Title_Inverse = 2131493117;
		SocialManager.Resource.Style.TextAppearance_AppCompat_Widget_Button = 2131493118;
		SocialManager.Resource.Style.TextAppearance_AppCompat_Widget_Button_Borderless_Colored = 2131493119;
		SocialManager.Resource.Style.TextAppearance_AppCompat_Widget_Button_Colored = 2131493120;
		SocialManager.Resource.Style.TextAppearance_AppCompat_Widget_Button_Inverse = 2131493121;
		SocialManager.Resource.Style.TextAppearance_AppCompat_Widget_DropDownItem = 2131493122;
		SocialManager.Resource.Style.TextAppearance_AppCompat_Widget_PopupMenu_Header = 2131493123;
		SocialManager.Resource.Style.TextAppearance_AppCompat_Widget_PopupMenu_Large = 2131493124;
		SocialManager.Resource.Style.TextAppearance_AppCompat_Widget_PopupMenu_Small = 2131493125;
		SocialManager.Resource.Style.TextAppearance_AppCompat_Widget_Switch = 2131493126;
		SocialManager.Resource.Style.TextAppearance_AppCompat_Widget_TextView_SpinnerItem = 2131493127;
		SocialManager.Resource.Style.TextAppearance_Compat_Notification = 2131493128;
		SocialManager.Resource.Style.TextAppearance_Compat_Notification_Info = 2131493129;
		SocialManager.Resource.Style.TextAppearance_Compat_Notification_Info_Media = 2131493130;
		SocialManager.Resource.Style.TextAppearance_Compat_Notification_Line2 = 2131493131;
		SocialManager.Resource.Style.TextAppearance_Compat_Notification_Line2_Media = 2131493132;
		SocialManager.Resource.Style.TextAppearance_Compat_Notification_Media = 2131493133;
		SocialManager.Resource.Style.TextAppearance_Compat_Notification_Time = 2131493134;
		SocialManager.Resource.Style.TextAppearance_Compat_Notification_Time_Media = 2131493135;
		SocialManager.Resource.Style.TextAppearance_Compat_Notification_Title = 2131493136;
		SocialManager.Resource.Style.TextAppearance_Compat_Notification_Title_Media = 2131493137;
		SocialManager.Resource.Style.TextAppearance_Widget_AppCompat_ExpandedMenu_Item = 2131493138;
		SocialManager.Resource.Style.TextAppearance_Widget_AppCompat_Toolbar_Subtitle = 2131493139;
		SocialManager.Resource.Style.TextAppearance_Widget_AppCompat_Toolbar_Title = 2131493140;
		SocialManager.Resource.Style.ThemeOverlay_AppCompat = 2131493163;
		SocialManager.Resource.Style.ThemeOverlay_AppCompat_ActionBar = 2131493164;
		SocialManager.Resource.Style.ThemeOverlay_AppCompat_Dark = 2131493165;
		SocialManager.Resource.Style.ThemeOverlay_AppCompat_Dark_ActionBar = 2131493166;
		SocialManager.Resource.Style.ThemeOverlay_AppCompat_Dialog = 2131493167;
		SocialManager.Resource.Style.ThemeOverlay_AppCompat_Dialog_Alert = 2131493168;
		SocialManager.Resource.Style.ThemeOverlay_AppCompat_Light = 2131493169;
		SocialManager.Resource.Style.Theme_AppCompat = 2131493141;
		SocialManager.Resource.Style.Theme_AppCompat_CompactMenu = 2131493142;
		SocialManager.Resource.Style.Theme_AppCompat_DayNight = 2131493143;
		SocialManager.Resource.Style.Theme_AppCompat_DayNight_DarkActionBar = 2131493144;
		SocialManager.Resource.Style.Theme_AppCompat_DayNight_Dialog = 2131493145;
		SocialManager.Resource.Style.Theme_AppCompat_DayNight_DialogWhenLarge = 2131493148;
		SocialManager.Resource.Style.Theme_AppCompat_DayNight_Dialog_Alert = 2131493146;
		SocialManager.Resource.Style.Theme_AppCompat_DayNight_Dialog_MinWidth = 2131493147;
		SocialManager.Resource.Style.Theme_AppCompat_DayNight_NoActionBar = 2131493149;
		SocialManager.Resource.Style.Theme_AppCompat_Dialog = 2131493150;
		SocialManager.Resource.Style.Theme_AppCompat_DialogWhenLarge = 2131493153;
		SocialManager.Resource.Style.Theme_AppCompat_Dialog_Alert = 2131493151;
		SocialManager.Resource.Style.Theme_AppCompat_Dialog_MinWidth = 2131493152;
		SocialManager.Resource.Style.Theme_AppCompat_Light = 2131493154;
		SocialManager.Resource.Style.Theme_AppCompat_Light_DarkActionBar = 2131493155;
		SocialManager.Resource.Style.Theme_AppCompat_Light_Dialog = 2131493156;
		SocialManager.Resource.Style.Theme_AppCompat_Light_DialogWhenLarge = 2131493159;
		SocialManager.Resource.Style.Theme_AppCompat_Light_Dialog_Alert = 2131493157;
		SocialManager.Resource.Style.Theme_AppCompat_Light_Dialog_MinWidth = 2131493158;
		SocialManager.Resource.Style.Theme_AppCompat_Light_NoActionBar = 2131493160;
		SocialManager.Resource.Style.Theme_AppCompat_NoActionBar = 2131493161;
		SocialManager.Resource.Style.tooltip_bubble_text = 2131493253;
		SocialManager.Resource.Style.Widget_AppCompat_ActionBar = 2131493170;
		SocialManager.Resource.Style.Widget_AppCompat_ActionBar_Solid = 2131493171;
		SocialManager.Resource.Style.Widget_AppCompat_ActionBar_TabBar = 2131493172;
		SocialManager.Resource.Style.Widget_AppCompat_ActionBar_TabText = 2131493173;
		SocialManager.Resource.Style.Widget_AppCompat_ActionBar_TabView = 2131493174;
		SocialManager.Resource.Style.Widget_AppCompat_ActionButton = 2131493175;
		SocialManager.Resource.Style.Widget_AppCompat_ActionButton_CloseMode = 2131493176;
		SocialManager.Resource.Style.Widget_AppCompat_ActionButton_Overflow = 2131493177;
		SocialManager.Resource.Style.Widget_AppCompat_ActionMode = 2131493178;
		SocialManager.Resource.Style.Widget_AppCompat_ActivityChooserView = 2131493179;
		SocialManager.Resource.Style.Widget_AppCompat_AutoCompleteTextView = 2131493180;
		SocialManager.Resource.Style.Widget_AppCompat_Button = 2131493181;
		SocialManager.Resource.Style.Widget_AppCompat_ButtonBar = 2131493187;
		SocialManager.Resource.Style.Widget_AppCompat_ButtonBar_AlertDialog = 2131493188;
		SocialManager.Resource.Style.Widget_AppCompat_Button_Borderless = 2131493182;
		SocialManager.Resource.Style.Widget_AppCompat_Button_Borderless_Colored = 2131493183;
		SocialManager.Resource.Style.Widget_AppCompat_Button_ButtonBar_AlertDialog = 2131493184;
		SocialManager.Resource.Style.Widget_AppCompat_Button_Colored = 2131493185;
		SocialManager.Resource.Style.Widget_AppCompat_Button_Small = 2131493186;
		SocialManager.Resource.Style.Widget_AppCompat_CompoundButton_CheckBox = 2131493189;
		SocialManager.Resource.Style.Widget_AppCompat_CompoundButton_RadioButton = 2131493190;
		SocialManager.Resource.Style.Widget_AppCompat_CompoundButton_Switch = 2131493191;
		SocialManager.Resource.Style.Widget_AppCompat_DrawerArrowToggle = 2131493192;
		SocialManager.Resource.Style.Widget_AppCompat_DropDownItem_Spinner = 2131493193;
		SocialManager.Resource.Style.Widget_AppCompat_EditText = 2131493194;
		SocialManager.Resource.Style.Widget_AppCompat_ImageButton = 2131493195;
		SocialManager.Resource.Style.Widget_AppCompat_Light_ActionBar = 2131493196;
		SocialManager.Resource.Style.Widget_AppCompat_Light_ActionBar_Solid = 2131493197;
		SocialManager.Resource.Style.Widget_AppCompat_Light_ActionBar_Solid_Inverse = 2131493198;
		SocialManager.Resource.Style.Widget_AppCompat_Light_ActionBar_TabBar = 2131493199;
		SocialManager.Resource.Style.Widget_AppCompat_Light_ActionBar_TabBar_Inverse = 2131493200;
		SocialManager.Resource.Style.Widget_AppCompat_Light_ActionBar_TabText = 2131493201;
		SocialManager.Resource.Style.Widget_AppCompat_Light_ActionBar_TabText_Inverse = 2131493202;
		SocialManager.Resource.Style.Widget_AppCompat_Light_ActionBar_TabView = 2131493203;
		SocialManager.Resource.Style.Widget_AppCompat_Light_ActionBar_TabView_Inverse = 2131493204;
		SocialManager.Resource.Style.Widget_AppCompat_Light_ActionButton = 2131493205;
		SocialManager.Resource.Style.Widget_AppCompat_Light_ActionButton_CloseMode = 2131493206;
		SocialManager.Resource.Style.Widget_AppCompat_Light_ActionButton_Overflow = 2131493207;
		SocialManager.Resource.Style.Widget_AppCompat_Light_ActionMode_Inverse = 2131493208;
		SocialManager.Resource.Style.Widget_AppCompat_Light_ActivityChooserView = 2131493209;
		SocialManager.Resource.Style.Widget_AppCompat_Light_AutoCompleteTextView = 2131493210;
		SocialManager.Resource.Style.Widget_AppCompat_Light_DropDownItem_Spinner = 2131493211;
		SocialManager.Resource.Style.Widget_AppCompat_Light_ListPopupWindow = 2131493212;
		SocialManager.Resource.Style.Widget_AppCompat_Light_ListView_DropDown = 2131493213;
		SocialManager.Resource.Style.Widget_AppCompat_Light_PopupMenu = 2131493214;
		SocialManager.Resource.Style.Widget_AppCompat_Light_PopupMenu_Overflow = 2131493215;
		SocialManager.Resource.Style.Widget_AppCompat_Light_SearchView = 2131493216;
		SocialManager.Resource.Style.Widget_AppCompat_Light_Spinner_DropDown_ActionBar = 2131493217;
		SocialManager.Resource.Style.Widget_AppCompat_ListMenuView = 2131493218;
		SocialManager.Resource.Style.Widget_AppCompat_ListPopupWindow = 2131493219;
		SocialManager.Resource.Style.Widget_AppCompat_ListView = 2131493220;
		SocialManager.Resource.Style.Widget_AppCompat_ListView_DropDown = 2131493221;
		SocialManager.Resource.Style.Widget_AppCompat_ListView_Menu = 2131493222;
		SocialManager.Resource.Style.Widget_AppCompat_PopupMenu = 2131493223;
		SocialManager.Resource.Style.Widget_AppCompat_PopupMenu_Overflow = 2131493224;
		SocialManager.Resource.Style.Widget_AppCompat_PopupWindow = 2131493225;
		SocialManager.Resource.Style.Widget_AppCompat_ProgressBar = 2131493226;
		SocialManager.Resource.Style.Widget_AppCompat_ProgressBar_Horizontal = 2131493227;
		SocialManager.Resource.Style.Widget_AppCompat_RatingBar = 2131493228;
		SocialManager.Resource.Style.Widget_AppCompat_RatingBar_Indicator = 2131493229;
		SocialManager.Resource.Style.Widget_AppCompat_RatingBar_Small = 2131493230;
		SocialManager.Resource.Style.Widget_AppCompat_SearchView = 2131493231;
		SocialManager.Resource.Style.Widget_AppCompat_SearchView_ActionBar = 2131493232;
		SocialManager.Resource.Style.Widget_AppCompat_SeekBar = 2131493233;
		SocialManager.Resource.Style.Widget_AppCompat_SeekBar_Discrete = 2131493234;
		SocialManager.Resource.Style.Widget_AppCompat_Spinner = 2131493235;
		SocialManager.Resource.Style.Widget_AppCompat_Spinner_DropDown = 2131493236;
		SocialManager.Resource.Style.Widget_AppCompat_Spinner_DropDown_ActionBar = 2131493237;
		SocialManager.Resource.Style.Widget_AppCompat_Spinner_Underlined = 2131493238;
		SocialManager.Resource.Style.Widget_AppCompat_TextView_SpinnerItem = 2131493239;
		SocialManager.Resource.Style.Widget_AppCompat_Toolbar = 2131493240;
		SocialManager.Resource.Style.Widget_AppCompat_Toolbar_Button_Navigation = 2131493241;
		SocialManager.Resource.Style.Widget_Compat_NotificationActionContainer = 2131493242;
		SocialManager.Resource.Style.Widget_Compat_NotificationActionText = 2131493243;
		SocialManager.Resource.Style.Widget_Support_CoordinatorLayout = 2131493244;
		SocialManager.Resource.Styleable.ActionBar = Styleable.ActionBar;
		SocialManager.Resource.Styleable.ActionBarLayout = Styleable.ActionBarLayout;
		SocialManager.Resource.Styleable.ActionBarLayout_android_layout_gravity = 0;
		SocialManager.Resource.Styleable.ActionBar_background = 0;
		SocialManager.Resource.Styleable.ActionBar_backgroundSplit = 1;
		SocialManager.Resource.Styleable.ActionBar_backgroundStacked = 2;
		SocialManager.Resource.Styleable.ActionBar_contentInsetEnd = 3;
		SocialManager.Resource.Styleable.ActionBar_contentInsetEndWithActions = 4;
		SocialManager.Resource.Styleable.ActionBar_contentInsetLeft = 5;
		SocialManager.Resource.Styleable.ActionBar_contentInsetRight = 6;
		SocialManager.Resource.Styleable.ActionBar_contentInsetStart = 7;
		SocialManager.Resource.Styleable.ActionBar_contentInsetStartWithNavigation = 8;
		SocialManager.Resource.Styleable.ActionBar_customNavigationLayout = 9;
		SocialManager.Resource.Styleable.ActionBar_displayOptions = 10;
		SocialManager.Resource.Styleable.ActionBar_divider = 11;
		SocialManager.Resource.Styleable.ActionBar_elevation = 12;
		SocialManager.Resource.Styleable.ActionBar_height = 13;
		SocialManager.Resource.Styleable.ActionBar_hideOnContentScroll = 14;
		SocialManager.Resource.Styleable.ActionBar_homeAsUpIndicator = 15;
		SocialManager.Resource.Styleable.ActionBar_homeLayout = 16;
		SocialManager.Resource.Styleable.ActionBar_icon = 17;
		SocialManager.Resource.Styleable.ActionBar_indeterminateProgressStyle = 18;
		SocialManager.Resource.Styleable.ActionBar_itemPadding = 19;
		SocialManager.Resource.Styleable.ActionBar_logo = 20;
		SocialManager.Resource.Styleable.ActionBar_navigationMode = 21;
		SocialManager.Resource.Styleable.ActionBar_popupTheme = 22;
		SocialManager.Resource.Styleable.ActionBar_progressBarPadding = 23;
		SocialManager.Resource.Styleable.ActionBar_progressBarStyle = 24;
		SocialManager.Resource.Styleable.ActionBar_subtitle = 25;
		SocialManager.Resource.Styleable.ActionBar_subtitleTextStyle = 26;
		SocialManager.Resource.Styleable.ActionBar_title = 27;
		SocialManager.Resource.Styleable.ActionBar_titleTextStyle = 28;
		SocialManager.Resource.Styleable.ActionMenuItemView = Styleable.ActionMenuItemView;
		SocialManager.Resource.Styleable.ActionMenuItemView_android_minWidth = 0;
		SocialManager.Resource.Styleable.ActionMenuView = Styleable.ActionMenuView;
		SocialManager.Resource.Styleable.ActionMode = Styleable.ActionMode;
		SocialManager.Resource.Styleable.ActionMode_background = 0;
		SocialManager.Resource.Styleable.ActionMode_backgroundSplit = 1;
		SocialManager.Resource.Styleable.ActionMode_closeItemLayout = 2;
		SocialManager.Resource.Styleable.ActionMode_height = 3;
		SocialManager.Resource.Styleable.ActionMode_subtitleTextStyle = 4;
		SocialManager.Resource.Styleable.ActionMode_titleTextStyle = 5;
		SocialManager.Resource.Styleable.ActivityChooserView = Styleable.ActivityChooserView;
		SocialManager.Resource.Styleable.ActivityChooserView_expandActivityOverflowButtonDrawable = 0;
		SocialManager.Resource.Styleable.ActivityChooserView_initialActivityCount = 1;
		SocialManager.Resource.Styleable.AlertDialog = Styleable.AlertDialog;
		SocialManager.Resource.Styleable.AlertDialog_android_layout = 0;
		SocialManager.Resource.Styleable.AlertDialog_buttonIconDimen = 1;
		SocialManager.Resource.Styleable.AlertDialog_buttonPanelSideLayout = 2;
		SocialManager.Resource.Styleable.AlertDialog_listItemLayout = 3;
		SocialManager.Resource.Styleable.AlertDialog_listLayout = 4;
		SocialManager.Resource.Styleable.AlertDialog_multiChoiceItemLayout = 5;
		SocialManager.Resource.Styleable.AlertDialog_showTitle = 6;
		SocialManager.Resource.Styleable.AlertDialog_singleChoiceItemLayout = 7;
		SocialManager.Resource.Styleable.AnimatedStateListDrawableCompat = Styleable.AnimatedStateListDrawableCompat;
		SocialManager.Resource.Styleable.AnimatedStateListDrawableCompat_android_constantSize = 3;
		SocialManager.Resource.Styleable.AnimatedStateListDrawableCompat_android_dither = 0;
		SocialManager.Resource.Styleable.AnimatedStateListDrawableCompat_android_enterFadeDuration = 4;
		SocialManager.Resource.Styleable.AnimatedStateListDrawableCompat_android_exitFadeDuration = 5;
		SocialManager.Resource.Styleable.AnimatedStateListDrawableCompat_android_variablePadding = 2;
		SocialManager.Resource.Styleable.AnimatedStateListDrawableCompat_android_visible = 1;
		SocialManager.Resource.Styleable.AnimatedStateListDrawableItem = Styleable.AnimatedStateListDrawableItem;
		SocialManager.Resource.Styleable.AnimatedStateListDrawableItem_android_drawable = 1;
		SocialManager.Resource.Styleable.AnimatedStateListDrawableItem_android_id = 0;
		SocialManager.Resource.Styleable.AnimatedStateListDrawableTransition = Styleable.AnimatedStateListDrawableTransition;
		SocialManager.Resource.Styleable.AnimatedStateListDrawableTransition_android_drawable = 0;
		SocialManager.Resource.Styleable.AnimatedStateListDrawableTransition_android_fromId = 2;
		SocialManager.Resource.Styleable.AnimatedStateListDrawableTransition_android_reversible = 3;
		SocialManager.Resource.Styleable.AnimatedStateListDrawableTransition_android_toId = 1;
		SocialManager.Resource.Styleable.AppCompatImageView = Styleable.AppCompatImageView;
		SocialManager.Resource.Styleable.AppCompatImageView_android_src = 0;
		SocialManager.Resource.Styleable.AppCompatImageView_srcCompat = 1;
		SocialManager.Resource.Styleable.AppCompatImageView_tint = 2;
		SocialManager.Resource.Styleable.AppCompatImageView_tintMode = 3;
		SocialManager.Resource.Styleable.AppCompatSeekBar = Styleable.AppCompatSeekBar;
		SocialManager.Resource.Styleable.AppCompatSeekBar_android_thumb = 0;
		SocialManager.Resource.Styleable.AppCompatSeekBar_tickMark = 1;
		SocialManager.Resource.Styleable.AppCompatSeekBar_tickMarkTint = 2;
		SocialManager.Resource.Styleable.AppCompatSeekBar_tickMarkTintMode = 3;
		SocialManager.Resource.Styleable.AppCompatTextHelper = Styleable.AppCompatTextHelper;
		SocialManager.Resource.Styleable.AppCompatTextHelper_android_drawableBottom = 2;
		SocialManager.Resource.Styleable.AppCompatTextHelper_android_drawableEnd = 6;
		SocialManager.Resource.Styleable.AppCompatTextHelper_android_drawableLeft = 3;
		SocialManager.Resource.Styleable.AppCompatTextHelper_android_drawableRight = 4;
		SocialManager.Resource.Styleable.AppCompatTextHelper_android_drawableStart = 5;
		SocialManager.Resource.Styleable.AppCompatTextHelper_android_drawableTop = 1;
		SocialManager.Resource.Styleable.AppCompatTextHelper_android_textAppearance = 0;
		SocialManager.Resource.Styleable.AppCompatTextView = Styleable.AppCompatTextView;
		SocialManager.Resource.Styleable.AppCompatTextView_android_textAppearance = 0;
		SocialManager.Resource.Styleable.AppCompatTextView_autoSizeMaxTextSize = 1;
		SocialManager.Resource.Styleable.AppCompatTextView_autoSizeMinTextSize = 2;
		SocialManager.Resource.Styleable.AppCompatTextView_autoSizePresetSizes = 3;
		SocialManager.Resource.Styleable.AppCompatTextView_autoSizeStepGranularity = 4;
		SocialManager.Resource.Styleable.AppCompatTextView_autoSizeTextType = 5;
		SocialManager.Resource.Styleable.AppCompatTextView_firstBaselineToTopHeight = 6;
		SocialManager.Resource.Styleable.AppCompatTextView_fontFamily = 7;
		SocialManager.Resource.Styleable.AppCompatTextView_lastBaselineToBottomHeight = 8;
		SocialManager.Resource.Styleable.AppCompatTextView_lineHeight = 9;
		SocialManager.Resource.Styleable.AppCompatTextView_textAllCaps = 10;
		SocialManager.Resource.Styleable.AppCompatTheme = Styleable.AppCompatTheme;
		SocialManager.Resource.Styleable.AppCompatTheme_actionBarDivider = 2;
		SocialManager.Resource.Styleable.AppCompatTheme_actionBarItemBackground = 3;
		SocialManager.Resource.Styleable.AppCompatTheme_actionBarPopupTheme = 4;
		SocialManager.Resource.Styleable.AppCompatTheme_actionBarSize = 5;
		SocialManager.Resource.Styleable.AppCompatTheme_actionBarSplitStyle = 6;
		SocialManager.Resource.Styleable.AppCompatTheme_actionBarStyle = 7;
		SocialManager.Resource.Styleable.AppCompatTheme_actionBarTabBarStyle = 8;
		SocialManager.Resource.Styleable.AppCompatTheme_actionBarTabStyle = 9;
		SocialManager.Resource.Styleable.AppCompatTheme_actionBarTabTextStyle = 10;
		SocialManager.Resource.Styleable.AppCompatTheme_actionBarTheme = 11;
		SocialManager.Resource.Styleable.AppCompatTheme_actionBarWidgetTheme = 12;
		SocialManager.Resource.Styleable.AppCompatTheme_actionButtonStyle = 13;
		SocialManager.Resource.Styleable.AppCompatTheme_actionDropDownStyle = 14;
		SocialManager.Resource.Styleable.AppCompatTheme_actionMenuTextAppearance = 15;
		SocialManager.Resource.Styleable.AppCompatTheme_actionMenuTextColor = 16;
		SocialManager.Resource.Styleable.AppCompatTheme_actionModeBackground = 17;
		SocialManager.Resource.Styleable.AppCompatTheme_actionModeCloseButtonStyle = 18;
		SocialManager.Resource.Styleable.AppCompatTheme_actionModeCloseDrawable = 19;
		SocialManager.Resource.Styleable.AppCompatTheme_actionModeCopyDrawable = 20;
		SocialManager.Resource.Styleable.AppCompatTheme_actionModeCutDrawable = 21;
		SocialManager.Resource.Styleable.AppCompatTheme_actionModeFindDrawable = 22;
		SocialManager.Resource.Styleable.AppCompatTheme_actionModePasteDrawable = 23;
		SocialManager.Resource.Styleable.AppCompatTheme_actionModePopupWindowStyle = 24;
		SocialManager.Resource.Styleable.AppCompatTheme_actionModeSelectAllDrawable = 25;
		SocialManager.Resource.Styleable.AppCompatTheme_actionModeShareDrawable = 26;
		SocialManager.Resource.Styleable.AppCompatTheme_actionModeSplitBackground = 27;
		SocialManager.Resource.Styleable.AppCompatTheme_actionModeStyle = 28;
		SocialManager.Resource.Styleable.AppCompatTheme_actionModeWebSearchDrawable = 29;
		SocialManager.Resource.Styleable.AppCompatTheme_actionOverflowButtonStyle = 30;
		SocialManager.Resource.Styleable.AppCompatTheme_actionOverflowMenuStyle = 31;
		SocialManager.Resource.Styleable.AppCompatTheme_activityChooserViewStyle = 32;
		SocialManager.Resource.Styleable.AppCompatTheme_alertDialogButtonGroupStyle = 33;
		SocialManager.Resource.Styleable.AppCompatTheme_alertDialogCenterButtons = 34;
		SocialManager.Resource.Styleable.AppCompatTheme_alertDialogStyle = 35;
		SocialManager.Resource.Styleable.AppCompatTheme_alertDialogTheme = 36;
		SocialManager.Resource.Styleable.AppCompatTheme_android_windowAnimationStyle = 1;
		SocialManager.Resource.Styleable.AppCompatTheme_android_windowIsFloating = 0;
		SocialManager.Resource.Styleable.AppCompatTheme_autoCompleteTextViewStyle = 37;
		SocialManager.Resource.Styleable.AppCompatTheme_borderlessButtonStyle = 38;
		SocialManager.Resource.Styleable.AppCompatTheme_buttonBarButtonStyle = 39;
		SocialManager.Resource.Styleable.AppCompatTheme_buttonBarNegativeButtonStyle = 40;
		SocialManager.Resource.Styleable.AppCompatTheme_buttonBarNeutralButtonStyle = 41;
		SocialManager.Resource.Styleable.AppCompatTheme_buttonBarPositiveButtonStyle = 42;
		SocialManager.Resource.Styleable.AppCompatTheme_buttonBarStyle = 43;
		SocialManager.Resource.Styleable.AppCompatTheme_buttonStyle = 44;
		SocialManager.Resource.Styleable.AppCompatTheme_buttonStyleSmall = 45;
		SocialManager.Resource.Styleable.AppCompatTheme_checkboxStyle = 46;
		SocialManager.Resource.Styleable.AppCompatTheme_checkedTextViewStyle = 47;
		SocialManager.Resource.Styleable.AppCompatTheme_colorAccent = 48;
		SocialManager.Resource.Styleable.AppCompatTheme_colorBackgroundFloating = 49;
		SocialManager.Resource.Styleable.AppCompatTheme_colorButtonNormal = 50;
		SocialManager.Resource.Styleable.AppCompatTheme_colorControlActivated = 51;
		SocialManager.Resource.Styleable.AppCompatTheme_colorControlHighlight = 52;
		SocialManager.Resource.Styleable.AppCompatTheme_colorControlNormal = 53;
		SocialManager.Resource.Styleable.AppCompatTheme_colorError = 54;
		SocialManager.Resource.Styleable.AppCompatTheme_colorPrimary = 55;
		SocialManager.Resource.Styleable.AppCompatTheme_colorPrimaryDark = 56;
		SocialManager.Resource.Styleable.AppCompatTheme_colorSwitchThumbNormal = 57;
		SocialManager.Resource.Styleable.AppCompatTheme_controlBackground = 58;
		SocialManager.Resource.Styleable.AppCompatTheme_dialogCornerRadius = 59;
		SocialManager.Resource.Styleable.AppCompatTheme_dialogPreferredPadding = 60;
		SocialManager.Resource.Styleable.AppCompatTheme_dialogTheme = 61;
		SocialManager.Resource.Styleable.AppCompatTheme_dividerHorizontal = 62;
		SocialManager.Resource.Styleable.AppCompatTheme_dividerVertical = 63;
		SocialManager.Resource.Styleable.AppCompatTheme_dropdownListPreferredItemHeight = 65;
		SocialManager.Resource.Styleable.AppCompatTheme_dropDownListViewStyle = 64;
		SocialManager.Resource.Styleable.AppCompatTheme_editTextBackground = 66;
		SocialManager.Resource.Styleable.AppCompatTheme_editTextColor = 67;
		SocialManager.Resource.Styleable.AppCompatTheme_editTextStyle = 68;
		SocialManager.Resource.Styleable.AppCompatTheme_homeAsUpIndicator = 69;
		SocialManager.Resource.Styleable.AppCompatTheme_imageButtonStyle = 70;
		SocialManager.Resource.Styleable.AppCompatTheme_listChoiceBackgroundIndicator = 71;
		SocialManager.Resource.Styleable.AppCompatTheme_listDividerAlertDialog = 72;
		SocialManager.Resource.Styleable.AppCompatTheme_listMenuViewStyle = 73;
		SocialManager.Resource.Styleable.AppCompatTheme_listPopupWindowStyle = 74;
		SocialManager.Resource.Styleable.AppCompatTheme_listPreferredItemHeight = 75;
		SocialManager.Resource.Styleable.AppCompatTheme_listPreferredItemHeightLarge = 76;
		SocialManager.Resource.Styleable.AppCompatTheme_listPreferredItemHeightSmall = 77;
		SocialManager.Resource.Styleable.AppCompatTheme_listPreferredItemPaddingLeft = 78;
		SocialManager.Resource.Styleable.AppCompatTheme_listPreferredItemPaddingRight = 79;
		SocialManager.Resource.Styleable.AppCompatTheme_panelBackground = 80;
		SocialManager.Resource.Styleable.AppCompatTheme_panelMenuListTheme = 81;
		SocialManager.Resource.Styleable.AppCompatTheme_panelMenuListWidth = 82;
		SocialManager.Resource.Styleable.AppCompatTheme_popupMenuStyle = 83;
		SocialManager.Resource.Styleable.AppCompatTheme_popupWindowStyle = 84;
		SocialManager.Resource.Styleable.AppCompatTheme_radioButtonStyle = 85;
		SocialManager.Resource.Styleable.AppCompatTheme_ratingBarStyle = 86;
		SocialManager.Resource.Styleable.AppCompatTheme_ratingBarStyleIndicator = 87;
		SocialManager.Resource.Styleable.AppCompatTheme_ratingBarStyleSmall = 88;
		SocialManager.Resource.Styleable.AppCompatTheme_searchViewStyle = 89;
		SocialManager.Resource.Styleable.AppCompatTheme_seekBarStyle = 90;
		SocialManager.Resource.Styleable.AppCompatTheme_selectableItemBackground = 91;
		SocialManager.Resource.Styleable.AppCompatTheme_selectableItemBackgroundBorderless = 92;
		SocialManager.Resource.Styleable.AppCompatTheme_spinnerDropDownItemStyle = 93;
		SocialManager.Resource.Styleable.AppCompatTheme_spinnerStyle = 94;
		SocialManager.Resource.Styleable.AppCompatTheme_switchStyle = 95;
		SocialManager.Resource.Styleable.AppCompatTheme_textAppearanceLargePopupMenu = 96;
		SocialManager.Resource.Styleable.AppCompatTheme_textAppearanceListItem = 97;
		SocialManager.Resource.Styleable.AppCompatTheme_textAppearanceListItemSecondary = 98;
		SocialManager.Resource.Styleable.AppCompatTheme_textAppearanceListItemSmall = 99;
		SocialManager.Resource.Styleable.AppCompatTheme_textAppearancePopupMenuHeader = 100;
		SocialManager.Resource.Styleable.AppCompatTheme_textAppearanceSearchResultSubtitle = 101;
		SocialManager.Resource.Styleable.AppCompatTheme_textAppearanceSearchResultTitle = 102;
		SocialManager.Resource.Styleable.AppCompatTheme_textAppearanceSmallPopupMenu = 103;
		SocialManager.Resource.Styleable.AppCompatTheme_textColorAlertDialogListItem = 104;
		SocialManager.Resource.Styleable.AppCompatTheme_textColorSearchUrl = 105;
		SocialManager.Resource.Styleable.AppCompatTheme_toolbarNavigationButtonStyle = 106;
		SocialManager.Resource.Styleable.AppCompatTheme_toolbarStyle = 107;
		SocialManager.Resource.Styleable.AppCompatTheme_tooltipForegroundColor = 108;
		SocialManager.Resource.Styleable.AppCompatTheme_tooltipFrameBackground = 109;
		SocialManager.Resource.Styleable.AppCompatTheme_viewInflaterClass = 110;
		SocialManager.Resource.Styleable.AppCompatTheme_windowActionBar = 111;
		SocialManager.Resource.Styleable.AppCompatTheme_windowActionBarOverlay = 112;
		SocialManager.Resource.Styleable.AppCompatTheme_windowActionModeOverlay = 113;
		SocialManager.Resource.Styleable.AppCompatTheme_windowFixedHeightMajor = 114;
		SocialManager.Resource.Styleable.AppCompatTheme_windowFixedHeightMinor = 115;
		SocialManager.Resource.Styleable.AppCompatTheme_windowFixedWidthMajor = 116;
		SocialManager.Resource.Styleable.AppCompatTheme_windowFixedWidthMinor = 117;
		SocialManager.Resource.Styleable.AppCompatTheme_windowMinWidthMajor = 118;
		SocialManager.Resource.Styleable.AppCompatTheme_windowMinWidthMinor = 119;
		SocialManager.Resource.Styleable.AppCompatTheme_windowNoTitle = 120;
		SocialManager.Resource.Styleable.ButtonBarLayout = Styleable.ButtonBarLayout;
		SocialManager.Resource.Styleable.ButtonBarLayout_allowStacking = 0;
		SocialManager.Resource.Styleable.CardView = Styleable.CardView;
		SocialManager.Resource.Styleable.CardView_android_minHeight = 1;
		SocialManager.Resource.Styleable.CardView_android_minWidth = 0;
		SocialManager.Resource.Styleable.CardView_cardBackgroundColor = 2;
		SocialManager.Resource.Styleable.CardView_cardCornerRadius = 3;
		SocialManager.Resource.Styleable.CardView_cardElevation = 4;
		SocialManager.Resource.Styleable.CardView_cardMaxElevation = 5;
		SocialManager.Resource.Styleable.CardView_cardPreventCornerOverlap = 6;
		SocialManager.Resource.Styleable.CardView_cardUseCompatPadding = 7;
		SocialManager.Resource.Styleable.CardView_contentPadding = 8;
		SocialManager.Resource.Styleable.CardView_contentPaddingBottom = 9;
		SocialManager.Resource.Styleable.CardView_contentPaddingLeft = 10;
		SocialManager.Resource.Styleable.CardView_contentPaddingRight = 11;
		SocialManager.Resource.Styleable.CardView_contentPaddingTop = 12;
		SocialManager.Resource.Styleable.ColorStateListItem = Styleable.ColorStateListItem;
		SocialManager.Resource.Styleable.ColorStateListItem_alpha = 2;
		SocialManager.Resource.Styleable.ColorStateListItem_android_alpha = 1;
		SocialManager.Resource.Styleable.ColorStateListItem_android_color = 0;
		SocialManager.Resource.Styleable.CompoundButton = Styleable.CompoundButton;
		SocialManager.Resource.Styleable.CompoundButton_android_button = 0;
		SocialManager.Resource.Styleable.CompoundButton_buttonTint = 1;
		SocialManager.Resource.Styleable.CompoundButton_buttonTintMode = 2;
		SocialManager.Resource.Styleable.com_facebook_like_view = Styleable.com_facebook_like_view;
		SocialManager.Resource.Styleable.com_facebook_like_view_com_facebook_auxiliary_view_position = 0;
		SocialManager.Resource.Styleable.com_facebook_like_view_com_facebook_foreground_color = 1;
		SocialManager.Resource.Styleable.com_facebook_like_view_com_facebook_horizontal_alignment = 2;
		SocialManager.Resource.Styleable.com_facebook_like_view_com_facebook_object_id = 3;
		SocialManager.Resource.Styleable.com_facebook_like_view_com_facebook_object_type = 4;
		SocialManager.Resource.Styleable.com_facebook_like_view_com_facebook_style = 5;
		SocialManager.Resource.Styleable.com_facebook_login_view = Styleable.com_facebook_login_view;
		SocialManager.Resource.Styleable.com_facebook_login_view_com_facebook_confirm_logout = 0;
		SocialManager.Resource.Styleable.com_facebook_login_view_com_facebook_login_text = 1;
		SocialManager.Resource.Styleable.com_facebook_login_view_com_facebook_logout_text = 2;
		SocialManager.Resource.Styleable.com_facebook_login_view_com_facebook_tooltip_mode = 3;
		SocialManager.Resource.Styleable.com_facebook_profile_picture_view = Styleable.com_facebook_profile_picture_view;
		SocialManager.Resource.Styleable.com_facebook_profile_picture_view_com_facebook_is_cropped = 0;
		SocialManager.Resource.Styleable.com_facebook_profile_picture_view_com_facebook_preset_size = 1;
		SocialManager.Resource.Styleable.CoordinatorLayout = Styleable.CoordinatorLayout;
		SocialManager.Resource.Styleable.CoordinatorLayout_keylines = 0;
		SocialManager.Resource.Styleable.CoordinatorLayout_Layout = Styleable.CoordinatorLayout_Layout;
		SocialManager.Resource.Styleable.CoordinatorLayout_Layout_android_layout_gravity = 0;
		SocialManager.Resource.Styleable.CoordinatorLayout_Layout_layout_anchor = 1;
		SocialManager.Resource.Styleable.CoordinatorLayout_Layout_layout_anchorGravity = 2;
		SocialManager.Resource.Styleable.CoordinatorLayout_Layout_layout_behavior = 3;
		SocialManager.Resource.Styleable.CoordinatorLayout_Layout_layout_dodgeInsetEdges = 4;
		SocialManager.Resource.Styleable.CoordinatorLayout_Layout_layout_insetEdge = 5;
		SocialManager.Resource.Styleable.CoordinatorLayout_Layout_layout_keyline = 6;
		SocialManager.Resource.Styleable.CoordinatorLayout_statusBarBackground = 1;
		SocialManager.Resource.Styleable.DrawerArrowToggle = Styleable.DrawerArrowToggle;
		SocialManager.Resource.Styleable.DrawerArrowToggle_arrowHeadLength = 0;
		SocialManager.Resource.Styleable.DrawerArrowToggle_arrowShaftLength = 1;
		SocialManager.Resource.Styleable.DrawerArrowToggle_barLength = 2;
		SocialManager.Resource.Styleable.DrawerArrowToggle_color = 3;
		SocialManager.Resource.Styleable.DrawerArrowToggle_drawableSize = 4;
		SocialManager.Resource.Styleable.DrawerArrowToggle_gapBetweenBars = 5;
		SocialManager.Resource.Styleable.DrawerArrowToggle_spinBars = 6;
		SocialManager.Resource.Styleable.DrawerArrowToggle_thickness = 7;
		SocialManager.Resource.Styleable.FontFamily = Styleable.FontFamily;
		SocialManager.Resource.Styleable.FontFamilyFont = Styleable.FontFamilyFont;
		SocialManager.Resource.Styleable.FontFamilyFont_android_font = 0;
		SocialManager.Resource.Styleable.FontFamilyFont_android_fontStyle = 2;
		SocialManager.Resource.Styleable.FontFamilyFont_android_fontVariationSettings = 4;
		SocialManager.Resource.Styleable.FontFamilyFont_android_fontWeight = 1;
		SocialManager.Resource.Styleable.FontFamilyFont_android_ttcIndex = 3;
		SocialManager.Resource.Styleable.FontFamilyFont_font = 5;
		SocialManager.Resource.Styleable.FontFamilyFont_fontStyle = 6;
		SocialManager.Resource.Styleable.FontFamilyFont_fontVariationSettings = 7;
		SocialManager.Resource.Styleable.FontFamilyFont_fontWeight = 8;
		SocialManager.Resource.Styleable.FontFamilyFont_ttcIndex = 9;
		SocialManager.Resource.Styleable.FontFamily_fontProviderAuthority = 0;
		SocialManager.Resource.Styleable.FontFamily_fontProviderCerts = 1;
		SocialManager.Resource.Styleable.FontFamily_fontProviderFetchStrategy = 2;
		SocialManager.Resource.Styleable.FontFamily_fontProviderFetchTimeout = 3;
		SocialManager.Resource.Styleable.FontFamily_fontProviderPackage = 4;
		SocialManager.Resource.Styleable.FontFamily_fontProviderQuery = 5;
		SocialManager.Resource.Styleable.GradientColor = Styleable.GradientColor;
		SocialManager.Resource.Styleable.GradientColorItem = Styleable.GradientColorItem;
		SocialManager.Resource.Styleable.GradientColorItem_android_color = 0;
		SocialManager.Resource.Styleable.GradientColorItem_android_offset = 1;
		SocialManager.Resource.Styleable.GradientColor_android_centerColor = 7;
		SocialManager.Resource.Styleable.GradientColor_android_centerX = 3;
		SocialManager.Resource.Styleable.GradientColor_android_centerY = 4;
		SocialManager.Resource.Styleable.GradientColor_android_endColor = 1;
		SocialManager.Resource.Styleable.GradientColor_android_endX = 10;
		SocialManager.Resource.Styleable.GradientColor_android_endY = 11;
		SocialManager.Resource.Styleable.GradientColor_android_gradientRadius = 5;
		SocialManager.Resource.Styleable.GradientColor_android_startColor = 0;
		SocialManager.Resource.Styleable.GradientColor_android_startX = 8;
		SocialManager.Resource.Styleable.GradientColor_android_startY = 9;
		SocialManager.Resource.Styleable.GradientColor_android_tileMode = 6;
		SocialManager.Resource.Styleable.GradientColor_android_type = 2;
		SocialManager.Resource.Styleable.LinearLayoutCompat = Styleable.LinearLayoutCompat;
		SocialManager.Resource.Styleable.LinearLayoutCompat_android_baselineAligned = 2;
		SocialManager.Resource.Styleable.LinearLayoutCompat_android_baselineAlignedChildIndex = 3;
		SocialManager.Resource.Styleable.LinearLayoutCompat_android_gravity = 0;
		SocialManager.Resource.Styleable.LinearLayoutCompat_android_orientation = 1;
		SocialManager.Resource.Styleable.LinearLayoutCompat_android_weightSum = 4;
		SocialManager.Resource.Styleable.LinearLayoutCompat_divider = 5;
		SocialManager.Resource.Styleable.LinearLayoutCompat_dividerPadding = 6;
		SocialManager.Resource.Styleable.LinearLayoutCompat_Layout = Styleable.LinearLayoutCompat_Layout;
		SocialManager.Resource.Styleable.LinearLayoutCompat_Layout_android_layout_gravity = 0;
		SocialManager.Resource.Styleable.LinearLayoutCompat_Layout_android_layout_height = 2;
		SocialManager.Resource.Styleable.LinearLayoutCompat_Layout_android_layout_weight = 3;
		SocialManager.Resource.Styleable.LinearLayoutCompat_Layout_android_layout_width = 1;
		SocialManager.Resource.Styleable.LinearLayoutCompat_measureWithLargestChild = 7;
		SocialManager.Resource.Styleable.LinearLayoutCompat_showDividers = 8;
		SocialManager.Resource.Styleable.ListPopupWindow = Styleable.ListPopupWindow;
		SocialManager.Resource.Styleable.ListPopupWindow_android_dropDownHorizontalOffset = 0;
		SocialManager.Resource.Styleable.ListPopupWindow_android_dropDownVerticalOffset = 1;
		SocialManager.Resource.Styleable.LoadingImageView = Styleable.LoadingImageView;
		SocialManager.Resource.Styleable.LoadingImageView_circleCrop = 0;
		SocialManager.Resource.Styleable.LoadingImageView_imageAspectRatio = 1;
		SocialManager.Resource.Styleable.LoadingImageView_imageAspectRatioAdjust = 2;
		SocialManager.Resource.Styleable.MenuGroup = Styleable.MenuGroup;
		SocialManager.Resource.Styleable.MenuGroup_android_checkableBehavior = 5;
		SocialManager.Resource.Styleable.MenuGroup_android_enabled = 0;
		SocialManager.Resource.Styleable.MenuGroup_android_id = 1;
		SocialManager.Resource.Styleable.MenuGroup_android_menuCategory = 3;
		SocialManager.Resource.Styleable.MenuGroup_android_orderInCategory = 4;
		SocialManager.Resource.Styleable.MenuGroup_android_visible = 2;
		SocialManager.Resource.Styleable.MenuItem = Styleable.MenuItem;
		SocialManager.Resource.Styleable.MenuItem_actionLayout = 13;
		SocialManager.Resource.Styleable.MenuItem_actionProviderClass = 14;
		SocialManager.Resource.Styleable.MenuItem_actionViewClass = 15;
		SocialManager.Resource.Styleable.MenuItem_alphabeticModifiers = 16;
		SocialManager.Resource.Styleable.MenuItem_android_alphabeticShortcut = 9;
		SocialManager.Resource.Styleable.MenuItem_android_checkable = 11;
		SocialManager.Resource.Styleable.MenuItem_android_checked = 3;
		SocialManager.Resource.Styleable.MenuItem_android_enabled = 1;
		SocialManager.Resource.Styleable.MenuItem_android_icon = 0;
		SocialManager.Resource.Styleable.MenuItem_android_id = 2;
		SocialManager.Resource.Styleable.MenuItem_android_menuCategory = 5;
		SocialManager.Resource.Styleable.MenuItem_android_numericShortcut = 10;
		SocialManager.Resource.Styleable.MenuItem_android_onClick = 12;
		SocialManager.Resource.Styleable.MenuItem_android_orderInCategory = 6;
		SocialManager.Resource.Styleable.MenuItem_android_title = 7;
		SocialManager.Resource.Styleable.MenuItem_android_titleCondensed = 8;
		SocialManager.Resource.Styleable.MenuItem_android_visible = 4;
		SocialManager.Resource.Styleable.MenuItem_contentDescription = 17;
		SocialManager.Resource.Styleable.MenuItem_iconTint = 18;
		SocialManager.Resource.Styleable.MenuItem_iconTintMode = 19;
		SocialManager.Resource.Styleable.MenuItem_numericModifiers = 20;
		SocialManager.Resource.Styleable.MenuItem_showAsAction = 21;
		SocialManager.Resource.Styleable.MenuItem_tooltipText = 22;
		SocialManager.Resource.Styleable.MenuView = Styleable.MenuView;
		SocialManager.Resource.Styleable.MenuView_android_headerBackground = 4;
		SocialManager.Resource.Styleable.MenuView_android_horizontalDivider = 2;
		SocialManager.Resource.Styleable.MenuView_android_itemBackground = 5;
		SocialManager.Resource.Styleable.MenuView_android_itemIconDisabledAlpha = 6;
		SocialManager.Resource.Styleable.MenuView_android_itemTextAppearance = 1;
		SocialManager.Resource.Styleable.MenuView_android_verticalDivider = 3;
		SocialManager.Resource.Styleable.MenuView_android_windowAnimationStyle = 0;
		SocialManager.Resource.Styleable.MenuView_preserveIconSpacing = 7;
		SocialManager.Resource.Styleable.MenuView_subMenuArrow = 8;
		SocialManager.Resource.Styleable.PopupWindow = Styleable.PopupWindow;
		SocialManager.Resource.Styleable.PopupWindowBackgroundState = Styleable.PopupWindowBackgroundState;
		SocialManager.Resource.Styleable.PopupWindowBackgroundState_state_above_anchor = 0;
		SocialManager.Resource.Styleable.PopupWindow_android_popupAnimationStyle = 1;
		SocialManager.Resource.Styleable.PopupWindow_android_popupBackground = 0;
		SocialManager.Resource.Styleable.PopupWindow_overlapAnchor = 2;
		SocialManager.Resource.Styleable.RecycleListView = Styleable.RecycleListView;
		SocialManager.Resource.Styleable.RecycleListView_paddingBottomNoButtons = 0;
		SocialManager.Resource.Styleable.RecycleListView_paddingTopNoTitle = 1;
		SocialManager.Resource.Styleable.SearchView = Styleable.SearchView;
		SocialManager.Resource.Styleable.SearchView_android_focusable = 0;
		SocialManager.Resource.Styleable.SearchView_android_imeOptions = 3;
		SocialManager.Resource.Styleable.SearchView_android_inputType = 2;
		SocialManager.Resource.Styleable.SearchView_android_maxWidth = 1;
		SocialManager.Resource.Styleable.SearchView_closeIcon = 4;
		SocialManager.Resource.Styleable.SearchView_commitIcon = 5;
		SocialManager.Resource.Styleable.SearchView_defaultQueryHint = 6;
		SocialManager.Resource.Styleable.SearchView_goIcon = 7;
		SocialManager.Resource.Styleable.SearchView_iconifiedByDefault = 8;
		SocialManager.Resource.Styleable.SearchView_layout = 9;
		SocialManager.Resource.Styleable.SearchView_queryBackground = 10;
		SocialManager.Resource.Styleable.SearchView_queryHint = 11;
		SocialManager.Resource.Styleable.SearchView_searchHintIcon = 12;
		SocialManager.Resource.Styleable.SearchView_searchIcon = 13;
		SocialManager.Resource.Styleable.SearchView_submitBackground = 14;
		SocialManager.Resource.Styleable.SearchView_suggestionRowLayout = 15;
		SocialManager.Resource.Styleable.SearchView_voiceIcon = 16;
		SocialManager.Resource.Styleable.SignInButton = Styleable.SignInButton;
		SocialManager.Resource.Styleable.SignInButton_buttonSize = 0;
		SocialManager.Resource.Styleable.SignInButton_colorScheme = 1;
		SocialManager.Resource.Styleable.SignInButton_scopeUris = 2;
		SocialManager.Resource.Styleable.Spinner = Styleable.Spinner;
		SocialManager.Resource.Styleable.Spinner_android_dropDownWidth = 3;
		SocialManager.Resource.Styleable.Spinner_android_entries = 0;
		SocialManager.Resource.Styleable.Spinner_android_popupBackground = 1;
		SocialManager.Resource.Styleable.Spinner_android_prompt = 2;
		SocialManager.Resource.Styleable.Spinner_popupTheme = 4;
		SocialManager.Resource.Styleable.StateListDrawable = Styleable.StateListDrawable;
		SocialManager.Resource.Styleable.StateListDrawableItem = Styleable.StateListDrawableItem;
		SocialManager.Resource.Styleable.StateListDrawableItem_android_drawable = 0;
		SocialManager.Resource.Styleable.StateListDrawable_android_constantSize = 3;
		SocialManager.Resource.Styleable.StateListDrawable_android_dither = 0;
		SocialManager.Resource.Styleable.StateListDrawable_android_enterFadeDuration = 4;
		SocialManager.Resource.Styleable.StateListDrawable_android_exitFadeDuration = 5;
		SocialManager.Resource.Styleable.StateListDrawable_android_variablePadding = 2;
		SocialManager.Resource.Styleable.StateListDrawable_android_visible = 1;
		SocialManager.Resource.Styleable.SwitchCompat = Styleable.SwitchCompat;
		SocialManager.Resource.Styleable.SwitchCompat_android_textOff = 1;
		SocialManager.Resource.Styleable.SwitchCompat_android_textOn = 0;
		SocialManager.Resource.Styleable.SwitchCompat_android_thumb = 2;
		SocialManager.Resource.Styleable.SwitchCompat_showText = 3;
		SocialManager.Resource.Styleable.SwitchCompat_splitTrack = 4;
		SocialManager.Resource.Styleable.SwitchCompat_switchMinWidth = 5;
		SocialManager.Resource.Styleable.SwitchCompat_switchPadding = 6;
		SocialManager.Resource.Styleable.SwitchCompat_switchTextAppearance = 7;
		SocialManager.Resource.Styleable.SwitchCompat_thumbTextPadding = 8;
		SocialManager.Resource.Styleable.SwitchCompat_thumbTint = 9;
		SocialManager.Resource.Styleable.SwitchCompat_thumbTintMode = 10;
		SocialManager.Resource.Styleable.SwitchCompat_track = 11;
		SocialManager.Resource.Styleable.SwitchCompat_trackTint = 12;
		SocialManager.Resource.Styleable.SwitchCompat_trackTintMode = 13;
		SocialManager.Resource.Styleable.TextAppearance = Styleable.TextAppearance;
		SocialManager.Resource.Styleable.TextAppearance_android_fontFamily = 10;
		SocialManager.Resource.Styleable.TextAppearance_android_shadowColor = 6;
		SocialManager.Resource.Styleable.TextAppearance_android_shadowDx = 7;
		SocialManager.Resource.Styleable.TextAppearance_android_shadowDy = 8;
		SocialManager.Resource.Styleable.TextAppearance_android_shadowRadius = 9;
		SocialManager.Resource.Styleable.TextAppearance_android_textColor = 3;
		SocialManager.Resource.Styleable.TextAppearance_android_textColorHint = 4;
		SocialManager.Resource.Styleable.TextAppearance_android_textColorLink = 5;
		SocialManager.Resource.Styleable.TextAppearance_android_textSize = 0;
		SocialManager.Resource.Styleable.TextAppearance_android_textStyle = 2;
		SocialManager.Resource.Styleable.TextAppearance_android_typeface = 1;
		SocialManager.Resource.Styleable.TextAppearance_fontFamily = 11;
		SocialManager.Resource.Styleable.TextAppearance_textAllCaps = 12;
		SocialManager.Resource.Styleable.Toolbar = Styleable.Toolbar;
		SocialManager.Resource.Styleable.Toolbar_android_gravity = 0;
		SocialManager.Resource.Styleable.Toolbar_android_minHeight = 1;
		SocialManager.Resource.Styleable.Toolbar_buttonGravity = 2;
		SocialManager.Resource.Styleable.Toolbar_collapseContentDescription = 3;
		SocialManager.Resource.Styleable.Toolbar_collapseIcon = 4;
		SocialManager.Resource.Styleable.Toolbar_contentInsetEnd = 5;
		SocialManager.Resource.Styleable.Toolbar_contentInsetEndWithActions = 6;
		SocialManager.Resource.Styleable.Toolbar_contentInsetLeft = 7;
		SocialManager.Resource.Styleable.Toolbar_contentInsetRight = 8;
		SocialManager.Resource.Styleable.Toolbar_contentInsetStart = 9;
		SocialManager.Resource.Styleable.Toolbar_contentInsetStartWithNavigation = 10;
		SocialManager.Resource.Styleable.Toolbar_logo = 11;
		SocialManager.Resource.Styleable.Toolbar_logoDescription = 12;
		SocialManager.Resource.Styleable.Toolbar_maxButtonHeight = 13;
		SocialManager.Resource.Styleable.Toolbar_navigationContentDescription = 14;
		SocialManager.Resource.Styleable.Toolbar_navigationIcon = 15;
		SocialManager.Resource.Styleable.Toolbar_popupTheme = 16;
		SocialManager.Resource.Styleable.Toolbar_subtitle = 17;
		SocialManager.Resource.Styleable.Toolbar_subtitleTextAppearance = 18;
		SocialManager.Resource.Styleable.Toolbar_subtitleTextColor = 19;
		SocialManager.Resource.Styleable.Toolbar_title = 20;
		SocialManager.Resource.Styleable.Toolbar_titleMargin = 21;
		SocialManager.Resource.Styleable.Toolbar_titleMarginBottom = 22;
		SocialManager.Resource.Styleable.Toolbar_titleMarginEnd = 23;
		SocialManager.Resource.Styleable.Toolbar_titleMargins = 26;
		SocialManager.Resource.Styleable.Toolbar_titleMarginStart = 24;
		SocialManager.Resource.Styleable.Toolbar_titleMarginTop = 25;
		SocialManager.Resource.Styleable.Toolbar_titleTextAppearance = 27;
		SocialManager.Resource.Styleable.Toolbar_titleTextColor = 28;
		SocialManager.Resource.Styleable.View = Styleable.View;
		SocialManager.Resource.Styleable.ViewBackgroundHelper = Styleable.ViewBackgroundHelper;
		SocialManager.Resource.Styleable.ViewBackgroundHelper_android_background = 0;
		SocialManager.Resource.Styleable.ViewBackgroundHelper_backgroundTint = 1;
		SocialManager.Resource.Styleable.ViewBackgroundHelper_backgroundTintMode = 2;
		SocialManager.Resource.Styleable.ViewStubCompat = Styleable.ViewStubCompat;
		SocialManager.Resource.Styleable.ViewStubCompat_android_id = 0;
		SocialManager.Resource.Styleable.ViewStubCompat_android_inflatedId = 2;
		SocialManager.Resource.Styleable.ViewStubCompat_android_layout = 1;
		SocialManager.Resource.Styleable.View_android_focusable = 1;
		SocialManager.Resource.Styleable.View_android_theme = 0;
		SocialManager.Resource.Styleable.View_paddingEnd = 2;
		SocialManager.Resource.Styleable.View_paddingStart = 3;
		SocialManager.Resource.Styleable.View_theme = 4;
		Spring.Comms.Resource.String.library_name = 2131427536;
		TRC_Helper_Andriod.Resource.String.ApplicationName = 2131427328;
		TRC_Helper_Andriod.Resource.String.Hello = 2131427329;
		TRC_Helper_Andriod.Resource.String.library_name = 2131427536;
	}
}
