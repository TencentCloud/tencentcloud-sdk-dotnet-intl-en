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

namespace TencentCloud.Ssm.V20190923.Models
{
    using System.Collections.Generic;

    public class UpdateRotationStatusRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Name of the cloud product credential.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecretName")]
        public string SecretName{ get; set; }

        /// <summary>
        /// Indicates whether rotation is enabled.
        /// true -- rotation is enabled;
        /// false -- rotation is disabled.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableRotation")]
        public bool? EnableRotation{ get; set; }

        /// <summary>
        /// Rotation period in days. Valid range: 30 to 365.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Frequency")]
        public long? Frequency{ get; set; }

        /// <summary>
        /// User-defined expected rotation start time in the format of 2006-01-02 15:04:05.
        /// If EnableRotation is true and RotationBeginTime is not specified, the current time is used by default.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RotationBeginTime")]
        public string RotationBeginTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SecretName", this.SecretName);
            this.SetParamSimple(map, prefix + "EnableRotation", this.EnableRotation);
            this.SetParamSimple(map, prefix + "Frequency", this.Frequency);
            this.SetParamSimple(map, prefix + "RotationBeginTime", this.RotationBeginTime);
        }
    }
}

