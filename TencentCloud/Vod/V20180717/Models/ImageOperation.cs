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

    public class ImageOperation : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Image processing type. Optional types:
        /// <li>Scale: Image thumbnail processing;</li>
        /// <li>CenterCut: image cropping;</li>
        /// <li>Blur: fuzzily process an image.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// Image thumbnail processing. This parameter is valid only when Type is Scale.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Scale")]
        public ImageScale Scale{ get; set; }

        /// <summary>
        /// Image crop processing. Valid only when Type is CenterCut.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CenterCut")]
        public ImageCenterCut CenterCut{ get; set; }

        /// <summary>
        /// Blur the image. This parameter is valid only when Type is Blur.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Blur")]
        public ImageBlur Blur{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamObj(map, prefix + "Scale.", this.Scale);
            this.SetParamObj(map, prefix + "CenterCut.", this.CenterCut);
            this.SetParamObj(map, prefix + "Blur.", this.Blur);
        }
    }
}

