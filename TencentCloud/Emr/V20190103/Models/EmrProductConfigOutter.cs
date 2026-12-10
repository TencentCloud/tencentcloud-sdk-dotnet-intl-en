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

namespace TencentCloud.Emr.V20190103.Models
{
    using System.Collections.Generic;

    public class EmrProductConfigOutter : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Software information.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SoftInfo")]
        public string[] SoftInfo{ get; set; }

        /// <summary>
        /// Number of Master nodes.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MasterNodeSize")]
        public long? MasterNodeSize{ get; set; }

        /// <summary>
        /// Number of Core nodes.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CoreNodeSize")]
        public long? CoreNodeSize{ get; set; }

        /// <summary>
        /// Number of Task nodes.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskNodeSize")]
        public long? TaskNodeSize{ get; set; }

        /// <summary>
        /// Number of Common nodes.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComNodeSize")]
        public long? ComNodeSize{ get; set; }

        /// <summary>
        /// Master node resources.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MasterResource")]
        public OutterResource MasterResource{ get; set; }

        /// <summary>
        /// Core node resources.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CoreResource")]
        public OutterResource CoreResource{ get; set; }

        /// <summary>
        /// Task node resources.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskResource")]
        public OutterResource TaskResource{ get; set; }

        /// <summary>
        /// Common node resources.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComResource")]
        public OutterResource ComResource{ get; set; }

        /// <summary>
        /// Whether COS is used.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OnCos")]
        public bool? OnCos{ get; set; }

        /// <summary>
        /// Charge type.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChargeType")]
        public long? ChargeType{ get; set; }

        /// <summary>
        /// Number of Router nodes.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RouterNodeSize")]
        public long? RouterNodeSize{ get; set; }

        /// <summary>
        /// Whether HA is supported.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SupportHA")]
        public bool? SupportHA{ get; set; }

        /// <summary>
        /// Whether security mode is supported.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecurityOn")]
        public bool? SecurityOn{ get; set; }

        /// <summary>
        /// Initial security group ID of the cluster.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecurityGroup")]
        public string SecurityGroup{ get; set; }

        /// <summary>
        /// Whether CBS encryption is enabled.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CbsEncrypt")]
        public long? CbsEncrypt{ get; set; }

        /// <summary>
        /// Custom application role.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplicationRole")]
        public string ApplicationRole{ get; set; }

        /// <summary>
        /// Security group ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecurityGroups")]
        public string[] SecurityGroups{ get; set; }

        /// <summary>
        /// SSH key ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublicKeyId")]
        public string PublicKeyId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "SoftInfo.", this.SoftInfo);
            this.SetParamSimple(map, prefix + "MasterNodeSize", this.MasterNodeSize);
            this.SetParamSimple(map, prefix + "CoreNodeSize", this.CoreNodeSize);
            this.SetParamSimple(map, prefix + "TaskNodeSize", this.TaskNodeSize);
            this.SetParamSimple(map, prefix + "ComNodeSize", this.ComNodeSize);
            this.SetParamObj(map, prefix + "MasterResource.", this.MasterResource);
            this.SetParamObj(map, prefix + "CoreResource.", this.CoreResource);
            this.SetParamObj(map, prefix + "TaskResource.", this.TaskResource);
            this.SetParamObj(map, prefix + "ComResource.", this.ComResource);
            this.SetParamSimple(map, prefix + "OnCos", this.OnCos);
            this.SetParamSimple(map, prefix + "ChargeType", this.ChargeType);
            this.SetParamSimple(map, prefix + "RouterNodeSize", this.RouterNodeSize);
            this.SetParamSimple(map, prefix + "SupportHA", this.SupportHA);
            this.SetParamSimple(map, prefix + "SecurityOn", this.SecurityOn);
            this.SetParamSimple(map, prefix + "SecurityGroup", this.SecurityGroup);
            this.SetParamSimple(map, prefix + "CbsEncrypt", this.CbsEncrypt);
            this.SetParamSimple(map, prefix + "ApplicationRole", this.ApplicationRole);
            this.SetParamArraySimple(map, prefix + "SecurityGroups.", this.SecurityGroups);
            this.SetParamSimple(map, prefix + "PublicKeyId", this.PublicKeyId);
        }
    }
}

