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

namespace TencentCloud.Cvm.V20170312.Models
{
    using System.Collections.Generic;

    public class KeyPair : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Key pair `ID`, the unique identifier of a key pair.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeyId")]
        public string KeyId{ get; set; }

        /// <summary>
        /// Key pair name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeyName")]
        public string KeyName{ get; set; }

        /// <summary>
        /// `ID` of the project to which a key pair belongs.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectId")]
        public long? ProjectId{ get; set; }

        /// <summary>
        /// Key pair description.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// Content of public key in a key pair.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublicKey")]
        public string PublicKey{ get; set; }

        /// <summary>
        /// Content of private key in a key pair. Tencent Cloud do not keep private keys. Please keep it properly.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrivateKey")]
        public string PrivateKey{ get; set; }

        /// <summary>
        /// `ID` list of instances associated with a key.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssociatedInstanceIds")]
        public string[] AssociatedInstanceIds{ get; set; }

        /// <summary>
        /// Creation time, which follows the `ISO8601` standard and uses `UTC` time in the format of `YYYY-MM-DDThh:mm:ssZ`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedTime")]
        public string CreatedTime{ get; set; }

        /// <summary>
        /// The list of tags bound to the key.
        /// Note: This field may return `null`, indicating that no valid value can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public Tag[] Tags{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "KeyId", this.KeyId);
            this.SetParamSimple(map, prefix + "KeyName", this.KeyName);
            this.SetParamSimple(map, prefix + "ProjectId", this.ProjectId);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "PublicKey", this.PublicKey);
            this.SetParamSimple(map, prefix + "PrivateKey", this.PrivateKey);
            this.SetParamArraySimple(map, prefix + "AssociatedInstanceIds.", this.AssociatedInstanceIds);
            this.SetParamSimple(map, prefix + "CreatedTime", this.CreatedTime);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
        }
    }
}

