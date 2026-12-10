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

namespace TencentCloud.Bi.V20220105.Models
{
    using System.Collections.Generic;

    public class CreateProjectRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Project name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// Background color of the logo.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ColorCode")]
        public string ColorCode{ get; set; }

        /// <summary>
        /// Project logo.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Logo")]
        public string Logo{ get; set; }

        /// <summary>
        /// Remarks.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Mark")]
        public string Mark{ get; set; }

        /// <summary>
        /// Whether to allow user requests.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsApply")]
        public bool? IsApply{ get; set; }

        /// <summary>
        /// Default dashboard.
        /// Value range:.
        /// 1: project dashboard. 
        /// 2: my dashboard.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefaultPanelType")]
        public long? DefaultPanelType{ get; set; }

        /// <summary>
        /// Management platform.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ManagePlatform")]
        public string ManagePlatform{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "ColorCode", this.ColorCode);
            this.SetParamSimple(map, prefix + "Logo", this.Logo);
            this.SetParamSimple(map, prefix + "Mark", this.Mark);
            this.SetParamSimple(map, prefix + "IsApply", this.IsApply);
            this.SetParamSimple(map, prefix + "DefaultPanelType", this.DefaultPanelType);
            this.SetParamSimple(map, prefix + "ManagePlatform", this.ManagePlatform);
        }
    }
}

