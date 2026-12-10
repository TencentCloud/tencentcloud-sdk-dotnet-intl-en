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

namespace TencentCloud.Dnspod.V20210323.Models
{
    using System.Collections.Generic;

    public class DomainInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Domain ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DomainId")]
        public ulong? DomainId{ get; set; }

        /// <summary>
        /// Domain status
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// DNS plan level
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Grade")]
        public string Grade{ get; set; }

        /// <summary>
        /// Domain group ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupId")]
        public ulong? GroupId{ get; set; }

        /// <summary>
        /// Whether the domain is starred
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsMark")]
        public string IsMark{ get; set; }

        /// <summary>
        /// TTL (DNS record cache time)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TTL")]
        public ulong? TTL{ get; set; }

        /// <summary>
        /// Whether CNAME flattening is enabled
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CnameSpeedup")]
        public string CnameSpeedup{ get; set; }

        /// <summary>
        /// Domain remarks
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Remark")]
        public string Remark{ get; set; }

        /// <summary>
        /// Domain Punycode
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Punycode")]
        public string Punycode{ get; set; }

        /// <summary>
        /// DNS status of the domain
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DnsStatus")]
        public string DnsStatus{ get; set; }

        /// <summary>
        /// NS list of the domain
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DnspodNsList")]
        public string[] DnspodNsList{ get; set; }

        /// <summary>
        /// Domain
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Domain")]
        public string Domain{ get; set; }

        /// <summary>
        /// Domain level ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GradeLevel")]
        public ulong? GradeLevel{ get; set; }

        /// <summary>
        /// Domain user ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserId")]
        public ulong? UserId{ get; set; }

        /// <summary>
        /// Whether the domain is a VIP domain
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsVip")]
        public string IsVip{ get; set; }

        /// <summary>
        /// Domain owner account
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Owner")]
        public string Owner{ get; set; }

        /// <summary>
        /// Domain level description
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GradeTitle")]
        public string GradeTitle{ get; set; }

        /// <summary>
        /// Domain creation time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedOn")]
        public string CreatedOn{ get; set; }

        /// <summary>
        /// Last update time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdatedOn")]
        public string UpdatedOn{ get; set; }

        /// <summary>
        /// Tencent Cloud account `Uin`
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uin")]
        public string Uin{ get; set; }

        /// <summary>
        /// NS list actually used by the domain
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ActualNsList")]
        public string[] ActualNsList{ get; set; }

        /// <summary>
        /// Number of domain records
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RecordCount")]
        public ulong? RecordCount{ get; set; }

        /// <summary>
        /// Alias of the domain account owner
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerNick")]
        public string OwnerNick{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DomainId", this.DomainId);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Grade", this.Grade);
            this.SetParamSimple(map, prefix + "GroupId", this.GroupId);
            this.SetParamSimple(map, prefix + "IsMark", this.IsMark);
            this.SetParamSimple(map, prefix + "TTL", this.TTL);
            this.SetParamSimple(map, prefix + "CnameSpeedup", this.CnameSpeedup);
            this.SetParamSimple(map, prefix + "Remark", this.Remark);
            this.SetParamSimple(map, prefix + "Punycode", this.Punycode);
            this.SetParamSimple(map, prefix + "DnsStatus", this.DnsStatus);
            this.SetParamArraySimple(map, prefix + "DnspodNsList.", this.DnspodNsList);
            this.SetParamSimple(map, prefix + "Domain", this.Domain);
            this.SetParamSimple(map, prefix + "GradeLevel", this.GradeLevel);
            this.SetParamSimple(map, prefix + "UserId", this.UserId);
            this.SetParamSimple(map, prefix + "IsVip", this.IsVip);
            this.SetParamSimple(map, prefix + "Owner", this.Owner);
            this.SetParamSimple(map, prefix + "GradeTitle", this.GradeTitle);
            this.SetParamSimple(map, prefix + "CreatedOn", this.CreatedOn);
            this.SetParamSimple(map, prefix + "UpdatedOn", this.UpdatedOn);
            this.SetParamSimple(map, prefix + "Uin", this.Uin);
            this.SetParamArraySimple(map, prefix + "ActualNsList.", this.ActualNsList);
            this.SetParamSimple(map, prefix + "RecordCount", this.RecordCount);
            this.SetParamSimple(map, prefix + "OwnerNick", this.OwnerNick);
        }
    }
}

