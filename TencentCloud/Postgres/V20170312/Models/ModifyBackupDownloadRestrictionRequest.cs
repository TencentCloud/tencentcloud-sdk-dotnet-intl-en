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

namespace TencentCloud.Postgres.V20170312.Models
{
    using System.Collections.Generic;

    public class ModifyBackupDownloadRestrictionRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Backup file download restriction type. valid values: NONE (unlimited, allows download from both private and public networks), INTRANET (only allows private network download), CUSTOMIZE (custom limits for download by vpc or ip). when the parameter value is CUSTOMIZE, at least one item must be filled in for vpc restriction and ip restriction.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RestrictionType")]
        public string RestrictionType{ get; set; }

        /// <summary>
        /// Whether VPC is allowed. Valid values: `ALLOW` (allow), `DENY` (deny).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcRestrictionEffect")]
        public string VpcRestrictionEffect{ get; set; }

        /// <summary>
        /// Specifies the vpc id list to allow or deny downloading backup files.
        /// **Note:** This input parameter performs a full replacement on all existing collections but not an incremental update. To modify it, import the expected full collections.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcIdSet")]
        public string[] VpcIdSet{ get; set; }

        /// <summary>
        /// Whether IP is allowed. Valid values: `ALLOW` (allow), `DENY` (deny).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IpRestrictionEffect")]
        public string IpRestrictionEffect{ get; set; }

        /// <summary>
        /// Specifies the ip list to allow or deny downloading backup files.
        /// **Note:** This input parameter performs a full replacement on all existing collections but not an incremental update. To modify it, import the expected full collections.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IpSet")]
        public string[] IpSet{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RestrictionType", this.RestrictionType);
            this.SetParamSimple(map, prefix + "VpcRestrictionEffect", this.VpcRestrictionEffect);
            this.SetParamArraySimple(map, prefix + "VpcIdSet.", this.VpcIdSet);
            this.SetParamSimple(map, prefix + "IpRestrictionEffect", this.IpRestrictionEffect);
            this.SetParamArraySimple(map, prefix + "IpSet.", this.IpSet);
        }
    }
}

