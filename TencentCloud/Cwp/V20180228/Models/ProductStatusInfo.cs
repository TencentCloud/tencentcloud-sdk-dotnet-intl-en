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

namespace TencentCloud.Cwp.V20180228.Models
{
    using System.Collections.Generic;

    public class ProductStatusInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Protection status. 1: unprotected; 2: protecting; 3: in trial; 4 expired
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FWUserStatus")]
        public ulong? FWUserStatus{ get; set; }

        /// <summary>
        /// Whether application for trial is available. True indicates yes.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CanApplyTrial")]
        public bool? CanApplyTrial{ get; set; }

        /// <summary>
        /// Reason for unavailable trial (Leave it blank if the trial is available.)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CanNotApplyReason")]
        public string CanNotApplyReason{ get; set; }

        /// <summary>
        /// Last trial end time (Leave it blank if no trial record exists.)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastTrialTime")]
        public string LastTrialTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "FWUserStatus", this.FWUserStatus);
            this.SetParamSimple(map, prefix + "CanApplyTrial", this.CanApplyTrial);
            this.SetParamSimple(map, prefix + "CanNotApplyReason", this.CanNotApplyReason);
            this.SetParamSimple(map, prefix + "LastTrialTime", this.LastTrialTime);
        }
    }
}

