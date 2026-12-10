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

namespace TencentCloud.Mdl.V20200326.Models
{
    using System.Collections.Generic;

    public class GeneralSetting : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Static image overlay configuration.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StaticImageSettings")]
        public StaticImageSettings StaticImageSettings{ get; set; }

        /// <summary>
        /// Real-time graphic overlay configuration.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MotionGraphicsSettings")]
        public MotionGraphicsSetting MotionGraphicsSettings{ get; set; }

        /// <summary>
        /// Thumbnail configuration
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ThumbnailSettings")]
        public ThumbnailSettings ThumbnailSettings{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "StaticImageSettings.", this.StaticImageSettings);
            this.SetParamObj(map, prefix + "MotionGraphicsSettings.", this.MotionGraphicsSettings);
            this.SetParamObj(map, prefix + "ThumbnailSettings.", this.ThumbnailSettings);
        }
    }
}

