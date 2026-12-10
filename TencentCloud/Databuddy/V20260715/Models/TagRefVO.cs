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

namespace TencentCloud.Databuddy.V20260715.Models
{
    using System.Collections.Generic;

    public class TagRefVO : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Tag ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LabelId")]
        public string LabelId{ get; set; }

        /// <summary>
        /// Tag value ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LabelValueId")]
        public string LabelValueId{ get; set; }

        /// <summary>
        /// Tag name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LabelName")]
        public string LabelName{ get; set; }

        /// <summary>
        /// Tag value.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LabelValue")]
        public string LabelValue{ get; set; }

        /// <summary>
        /// Indicates whether it has expired.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Stale")]
        public bool? Stale{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "LabelId", this.LabelId);
            this.SetParamSimple(map, prefix + "LabelValueId", this.LabelValueId);
            this.SetParamSimple(map, prefix + "LabelName", this.LabelName);
            this.SetParamSimple(map, prefix + "LabelValue", this.LabelValue);
            this.SetParamSimple(map, prefix + "Stale", this.Stale);
        }
    }
}

