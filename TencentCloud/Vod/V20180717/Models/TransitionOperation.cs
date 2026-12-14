/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Vod.V20180717.Models
{
    using System.Collections.Generic;

    public class TransitionOperation : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Transition type. Valid values:
        /// <ul>
        /// <li>Image transition operation, used for transition processing between images of two video clips:
        /// <ul>
        /// <li>ImageFadeInFadeOut: images fade in and fade out. </li>
        /// <li>BowTieHorizontal: horizontal bow tie. </li>
        /// <li>BowTieVertical: vertical bow tie. </li>
        /// <li>ButterflyWaveScrawler: wave. </li>
        /// <li>Cannabisleaf: maple leaf. </li>
        /// <li>Circle: arc shrink and expand. </li>
        /// <li>CircleCrop: circle gather. </li>
        /// <li>Circleopen: ellipse gather. </li>
        /// <li>Crosswarp: horizontal warp. </li>
        /// <li>Cube: cube. </li>
        /// <li>DoomScreenTransition: curtain. </li>
        /// <li>Doorway: doorway. </li>
        /// <li>Dreamy: wave. </li>
        /// <li>DreamyZoom: horizontal gather. </li>
        /// <li>FilmBurn: fire burn. </li>
        /// <li>GlitchMemories: shake. </li>
        /// <li>Heart: heart. </li>
        /// <li>InvertedPageCurl: page curl. </li>
        /// <li>Luma: erosion. </li>
        /// <li>Mosaic: mosaic. </li>
        /// <li>Pinwheel: pinwheel. </li>
        /// <li>PolarFunction: elliptical diffusion. </li>
        /// <li>PolkaDotsCurtain: arc diffusion. </li>
        /// <li>Radial: radar scan </li>
        /// <li>RotateScaleFade: rotate scale fade. </li>
        /// <li>Squeeze: squeeze. </li>
        /// <li>Swap: swap. </li>
        /// <li>Swirl: swirl. </li>
        /// <li>UndulatingBurnOutSwirl: undulating burn out swirl. </li>
        /// <li>Windowblinds: window blinds. </li>
        /// <li>WipeDown: wipe down. </li>
        /// <li>WipeLeft: wipe left. </li>
        /// <li>WipeRight: wipe right. </li>
        /// <li>WipeUp: wipe up. </li>
        /// <li>ZoomInCircles: zoom in circles. </li>
        /// </ul>
        /// </li>
        /// <li>Audio transition operations, used for transition processing between two audio clips:
        /// <ul>
        /// <li>AudioFadeInFadeOut: audio fade in and fade out. </li>
        /// </ul>
        /// </li>
        /// </ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Type", this.Type);
        }
    }
}

