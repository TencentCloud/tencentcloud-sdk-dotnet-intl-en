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

    public class MediaAiAnalysisFrameTagItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Frame-by-frame label name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tag")]
        public string Tag{ get; set; }

        /// <summary>
        /// List of categories for the frame-by-frame label name. CategorySet.N represents the (N+1)th level category.
        /// For example, if Tag is "tower", CategorySet contains two elements: CategorySet.0 is "scene", and CategorySet.1 is "building", indicating that the frame-by-frame label is "tower", with the level-1 category being "scene" and the level-2 category being "building".
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CategorySet")]
        public string[] CategorySet{ get; set; }

        /// <summary>
        /// Confidence score of the frame-by-frame label. Valid values: 0–100.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Confidence")]
        public float? Confidence{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Tag", this.Tag);
            this.SetParamArraySimple(map, prefix + "CategorySet.", this.CategorySet);
            this.SetParamSimple(map, prefix + "Confidence", this.Confidence);
        }
    }
}

