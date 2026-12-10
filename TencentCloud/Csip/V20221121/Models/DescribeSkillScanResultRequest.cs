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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class DescribeSkillScanResultRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>SHA256 Hash of the ZIP file.<br>Parameter format: sha256:&lt;64-bit hex&gt;</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContentHash")]
        public string ContentHash{ get; set; }

        /// <summary>
        /// <p>Specifies the engine version number.<br>For valid values, see the response of the CreateSkillScan API.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EngineVersion")]
        public long? EngineVersion{ get; set; }

        /// <summary>
        /// <p>Validity period of the signed report URL.<br>Unit: hour.<br>Default value: 8760 (1 year).<br>Note: This parameter takes effect on the returned ReportURL.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReportURLExpireHours")]
        public long? ReportURLExpireHours{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ContentHash", this.ContentHash);
            this.SetParamSimple(map, prefix + "EngineVersion", this.EngineVersion);
            this.SetParamSimple(map, prefix + "ReportURLExpireHours", this.ReportURLExpireHours);
        }
    }
}

